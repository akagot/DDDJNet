# 🛡️ DDDJNet 异常处理完全指南

> **让每一个异常都"有意义"——不抛栈,不漏内部,不返 500。**

---

## 📑 目录

- [为什么需要统一异常处理](#为什么需要统一异常处理)
- [DDDJNet 的三层异常分类](#dddjnet-的三层异常分类)
- [Application 层的业务异常基类](#application-层的业务异常基类)
- [API 层的全局中间件](#api-层的全局中间件)
- [Result 模式 vs 异常](#result-模式-vs-异常)
- [Error → HTTP 状态码映射](#error--http-状态码映射)
- [RFC 7807 ProblemDetails](#rfc-7807-problemdetails)
- [OpenTelemetry 关联](#opentelemetry-关联)
- [最佳实践清单](#最佳实践清单)
- [常见陷阱](#常见陷阱)
- [完整示例](#完整示例)

---

## 为什么需要统一异常处理

如果每个端点都这样写:

```csharp
app.MapPost("/api/v1/orders", async (CreateOrderCommand cmd, ISender sender) =>
{
    try
    {
        var result = await sender.Send(cmd);
        return result.ToHttpResult();
    }
    catch (DbUpdateConcurrencyException) { return Results.Conflict(); }
    catch (DbUpdateException) { return Results.BadRequest(); }
    catch (ValidationException) { return Results.UnprocessableEntity(); }
    catch (Exception) { return Results.Problem(); }
});
```

你会陷入"3 个端点 3 种风格,3 个月后没人能维护"的噩梦。

**DDDJNet 的答案是**:
1. 用 `Result<T>` 让**业务错误**走"显式返回"路径,完全不抛异常
2. 用 **`AppException`** 承载**可预期的"穿透异常"**(如 `ValidationException` / `NotFoundException`)
3. 用 **`ExceptionHandlingMiddleware`** 兜底所有"不可预期"异常,统一返回 ProblemDetails

> ✅ 99% 的业务失败 → `Result.Failure(...)`  
> ⚠️ 1% 的系统异常 → `throw new AppException(...)`  
> 🔥 0.01% 真正的 Bug → 全局中间件统一 500

---

## DDDJNet 的三层异常分类

| 层级 | 表达方式 | 例子 | 是否抛异常 |
|------|----------|------|-----------|
| **业务失败** | `Result<T>.Failure(error)` | "订单状态不允许改"、"库存不足" | ❌ 不抛 |
| **预期异常** | `throw new AppException(statusCode, code, message)` | "Idempotency-Key 冲突" | ⚠️ 抛但**带语义** |
| **未预期异常** | 自然抛出的系统异常 | NullReference、DbUpdate | 🔥 兜底 500 |

### 三层的关系

```csharp
// ✅ 业务失败:用 Result
public Result<OrderId> Pay(...)
{
    if (Status != OrderStatus.Placed)
        return Result<OrderId>.Failure(new Error(
            ErrorType.Validation,
            "order.invalid_status",
            "当前状态不允许支付。"));
    // ...
}

// ✅ 预期异常:用 AppException
public async Task<Order> GetByIdAsync(OrderId id, CancellationToken ct)
{
    var order = await _repo.FirstOrDefaultAsync(new OrderByIdSpec(id), ct);
    if (order is null)
        throw new NotFoundException($"订单 {id} 不存在。"); // ← 走中间件 404
    return order;
}

// ✅ 不可预期:让异常自然抛出
//   ExceptionHandlingMiddleware 会自动包成 500
```

---

## Application 层的业务异常基类

`DDDJNet.Application/Common/Exceptions/AppException.cs`:

```csharp
namespace DDDJNet.Application.Common.Exceptions;

/// <summary>DDDJNet 业务异常的"基类"——所有可预期的、应当被中间件统一格式化的异常都继承它。</summary>
public abstract class AppException : Exception
{
    /// <summary>HTTP 状态码(如 400 / 404 / 409)。</summary>
    public int StatusCode { get; }

    /// <summary>错误码(供前端编程处理,如 "order.not_found")。</summary>
    public string Code { get; }

    protected AppException(int statusCode, string code, string message)
        : base(message)
    {
        StatusCode = statusCode;
        Code = code;
    }
}

/// <summary>404 - 资源不存在。</summary>
public sealed class NotFoundException : AppException
{
    public NotFoundException(string message) : base(404, "not_found", message) { }
    public NotFoundException(string code, string message) : base(404, code, message) { }
}

/// <summary>400 - 字段校验失败。</summary>
public sealed class ValidationException : AppException
{
    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public ValidationException(IReadOnlyDictionary<string, string[]> errors)
        : base(400, "validation_failed", "请求字段验证失败。")
    {
        Errors = errors;
    }
}

/// <summary>409 - 业务冲突(乐观并发 / 重复提交 / 状态机冲突)。</summary>
public sealed class ConflictException : AppException
{
    public ConflictException(string message) : base(409, "conflict", message) { }
    public ConflictException(string code, string message) : base(409, code, message) { }
}

/// <summary>401 - 未认证。</summary>
public sealed class UnauthorizedException : AppException
{
    public UnauthorizedException(string message = "未认证。")
        : base(401, "unauthorized", message) { }
}

/// <summary>403 - 已认证但无权限。</summary>
public sealed class ForbiddenException : AppException
{
    public ForbiddenException(string message = "无权限访问。")
        : base(403, "forbidden", message) { }
}

/// <summary>422 - 业务规则不满足(语法 OK 但语义不行)。</summary>
public sealed class UnprocessableException : AppException
{
    public UnprocessableException(string code, string message)
        : base(422, code, message) { }
}
```

### 在 Handler 中使用

```csharp
public sealed class GetOrderHandler : IRequestHandler<GetOrderQuery, Result<OrderDto>>
{
    private readonly IOrderRepository _repo;
    private readonly IMapper _mapper;

    public GetOrderHandler(IOrderRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<Result<OrderDto>> Handle(GetOrderQuery q, CancellationToken ct)
    {
        var order = await _repo.GetByIdAsync(new OrderId(q.Id), ct);
        if (order is null)
            return Result<OrderDto>.Failure(new Error(
                ErrorType.NotFound,
                "order.not_found",
                $"订单 {q.Id} 不存在。"));

        return _mapper.ToDto(order);
    }
}
```

> 推荐用 `Result.Failure(Error)` 而非 `throw NotFoundException`,因为前端能用一个 `error.Code` 做分支处理。  
> 抛 `AppException` 仅在**非 Query 路径**(如后台 Worker)或**需要被中间件统一处理**的场景。

---

## API 层的全局中间件

`src/DDDJNet.Api/Common/ExceptionHandlingMiddleware.cs`:

```csharp
using System.Net;
using System.Text.Json;
using DDDJNet.Application.Common.Exceptions;
using DDDJNet.Shared.Common;
using Microsoft.AspNetCore.Http;

namespace DDDJNet.Api.Common;

/// <summary>
/// 全局异常处理中间件。把所有异常统一转成 RFC 7807 ProblemDetails,
/// 让前端拿到格式一致、可编程处理的错误对象。
/// </summary>
public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (AppException ex) // ← 已知业务异常
        {
            await WriteProblemAsync(context, ex.StatusCode, ex.Code, ex.Message);
        }
        catch (Exception ex) // ← 未知异常,绝不泄漏内部堆栈
        {
            _logger.LogError(ex, "未处理异常 {@Path}", context.Request.Path);
            await WriteProblemAsync(context, 500, "internal_error", "服务器开小差了,请稍后再试。");
        }
    }

    private static async Task WriteProblemAsync(HttpContext context, int statusCode, string code, string message)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json; charset=utf-8";

        var payload = new ProblemDetailsBody(
            Type: $"https://docs.dddjnet.com/errors/{code}",
            Title: code,
            Status: statusCode,
            Detail: message);
        var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        });
        await context.Response.WriteAsync(json);
    }
}

public sealed record ErrorResponse(string Code, string Message, int StatusCode);
```

### 在 `Program.cs` 中挂载

```csharp
// ⚠️ 顺序:必须放在管道最前面,才能兜住所有后续异常
app.UseMiddleware<ExceptionHandlingMiddleware>();
```

---

## Result 模式 vs 异常

| 维度 | Result 模式 | 异常 |
|------|-------------|------|
| **适用** | 业务可预期的失败 | 不可预期的系统错误 |
| **栈性能** | 零开销(值类型) | 捕获栈约 1-3μs |
| **类型安全** | ✅ 编译期强制处理 | ❌ 调用方常忽略 |
| **控制流** | 显式(if-else) | 隐式(catch) |
| **测试性** | 直接断言 `IsSuccess` | 需要 `Assert.Throws` |
| **AOT 友好** | ✅ | ✅ |

### 何时用哪个?

```csharp
// ✅ 业务规则违反 → Result
if (order.Status != OrderStatus.Placed)
    return Result<OrderId>.Failure("order.invalid_status", "当前状态不允许改。");

// ✅ 资源未找到(查询路径) → Result
if (await _repo.GetByIdAsync(id, ct) is not { } entity)
    return Result<Entity>.Failure("entity.not_found", "实体不存在。");

// ✅ 资源未找到(命令路径) → AppException(让中间件处理)
if (entity is null)
    throw new NotFoundException($"entity:{id}");

// 🔥 系统级异常(数据库连不上、文件找不到)→ 不用 catch,自然抛出
//   中间件兜底 500
```

> 💡 **经验法则**:能在不抛异常的情况下表达失败,就不要抛。

---

## Error → HTTP 状态码映射

`Result<T>` 的 `Error.Type` 决定 HTTP 状态码:

| `ErrorType` | HTTP | 含义 |
|-------------|------|------|
| `Validation` | 400 | 字段验证失败 |
| `NotFound` | 404 | 资源不存在 |
| `Conflict` | 409 | 乐观并发 / 重复提交 / 状态机冲突 |
| `Unauthorized` | 401 | 未认证 |
| `Forbidden` | 403 | 已认证但无权限 |
| `Failure` | 422 | 业务规则不满足 |
| `Unexpected` | 500 | 兜底类型(很少用) |

映射在 `Error.ToHttpStatusCode()` 中实现(在 `DDDJNet.Shared`):

```csharp
public static int ToHttpStatusCode(this ErrorType type) => type switch
{
    ErrorType.Validation   => StatusCodes.Status400BadRequest,
    ErrorType.NotFound     => StatusCodes.Status404NotFound,
    ErrorType.Conflict     => StatusCodes.Status409Conflict,
    ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
    ErrorType.Forbidden    => StatusCodes.Status403Forbidden,
    ErrorType.Failure      => StatusCodes.Status422UnprocessableEntity,
    _                      => StatusCodes.Status500InternalServerError,
};
```

---

## RFC 7807 ProblemDetails

`DDDJNet` 完全遵循 [RFC 7807](https://datatracker.ietf.org/doc/html/rfc7807),响应体格式:

```json
{
  "type": "https://docs.dddjnet.com/errors/order.not_found",
  "title": "order.not_found",
  "status": 404,
  "detail": "订单 12345 不存在。",
  "instance": "/api/v1/orders/12345",
  "traceId": "0HMOO8JLQF7K4:00000001",
  "extensions": {
    "errors": {
      "quantity": ["数量必须大于 0"]
    }
  }
}
```

### 字段说明

| 字段 | 必填 | 说明 |
|------|------|------|
| `type` | ✅ | 错误文档 URL(前端可读这里的人类语言说明) |
| `title` | ✅ | 错误代码(短、机器友好) |
| `status` | ✅ | HTTP 状态码 |
| `detail` | ❌ | 人类可读描述 |
| `instance` | ❌ | 出错的 URI |
| `traceId` | ❌ | 分布式追踪 ID(便于排查) |
| `errors` | ❌ | 字段级错误(批量) |

### 前端如何用

```javascript
async function createOrder(cmd) {
  const res = await fetch('/api/v1/orders', { method: 'POST', body: JSON.stringify(cmd) });
  if (!res.ok) {
    const problem = await res.json();  // ← RFC 7807 标准化错误体
    if (problem.status === 409) {
      // 业务冲突:弹 Toast
      toast.error(problem.detail);
    } else if (problem.status === 400) {
      // 字段错误:逐个显示
      for (const [field, msgs] of Object.entries(problem.extensions?.errors ?? {})) {
        showFieldError(field, msgs[0]);
      }
    } else if (problem.status === 500) {
      // 服务异常:一键上报带 traceId
      reportError({ ...problem, userAction: 'create_order' });
    }
    return;
  }
  const order = await res.json();
  // ...
}
```

---

## OpenTelemetry 关联

`ExceptionHandlingMiddleware` 输出的 `traceId` 与 OTel 自动关联,前端报错时携带这个 ID,SRE 在 Grafana / Jaeger 中**一键还原现场**。

### 自动注入 traceId

中间件扩展(可选):

```csharp
private static async Task WriteProblemAsync(HttpContext context, int statusCode, string code, string message)
{
    // 1. 设置 OTel 状态
    var activity = Activity.Current;
    if (activity is not null)
        activity.SetStatus(ActivityStatusCode.Error, message);

    // 2. 把 traceId 写进响应体
    var traceId = activity?.TraceId.ToString() ?? context.TraceIdentifier;

    var payload = new ProblemDetailsBody(
        Type: $"https://docs.dddjnet.com/errors/{code}",
        Title: code,
        Status: statusCode,
        Detail: message,
        Extensions: new() { ["traceId"] = traceId });

    context.Response.StatusCode = statusCode;
    context.Response.ContentType = "application/problem+json; charset=utf-8";
    await context.Response.WriteAsync(JsonSerializer.Serialize(payload, /* options */));
}
```

### 在 Grafana 中查

```
traceId = "0HMOO8JLQF7K4:00000001"
→ 一键看到完整调用链 + 异常栈
```

---

## 最佳实践清单

### ✅ DO

1. **业务失败用 `Result.Failure`**,不要抛异常
2. **AppException 仅在"必须被中间件统一处理"的场景**用(如 idempotency 冲突)
3. **每个 Error 都有"机器可读 Code"**(`order.not_found`,而非 `404`)
4. **每个 Error 都有"人类可读 Message"**(中文/英文按用户语言)
5. **500 错误不要暴露内部堆栈**——用户拿到 `internal_error` 即可,开发者在日志/OTel 里看
6. **500 错误自动写日志 + 设置 OTel Error 状态**
7. **客户端报错带上 traceId**,后端可定位
8. **ProblemDetails 始终是 `application/problem+json`**(符合 RFC 7807)
9. **错误 Code 命名空间化**(`order.not_found`、`auth.unauthorized`),便于前端 switch
10. **批量校验错误聚合到 `extensions.errors`** 一次性返回

### ❌ DON'T

1. **不要为业务失败抛 `Exception`**——这是 DDDJNet 最大的反模式
2. **不要在 catch 里返回 `Results.Problem()`**——统一交给中间件
3. **不要吞掉异常**(`catch (Exception) { }`)——至少有日志
4. **不要用魔法数字**(500/400)— 用 `StatusCodes.Status500InternalServerError`
5. **不要泄露内部细节**(SQL 错误码、堆栈、连接字符串)到 500 响应
6. **不要让 Result 失败链超过 3 层**——要么就地处理,要么上抛 AppException
7. **不要在 Error.Code 中包含变量**(`order.not_found_12345`)——Code 应稳定,Detail 描述动态部分

---

## 常见陷阱

### 陷阱 1:把业务失败包装成异常

```csharp
// ❌ 反例:用异常表达"业务不满足"
public async Task<Order> CreateOrder(CreateOrderCommand cmd)
{
    if (cmd.Quantity <= 0)
        throw new ValidationException("quantity", "数量必须大于 0"); // ← 浪费异常
    // ...
}

// ✅ 正例:用 Result
public Result<OrderId> Place(...)
{
    if (qty <= 0)
        return Result<OrderId>.Failure(new Error(
            ErrorType.Validation,
            "order.invalid_qty",
            "数量必须大于 0。"));
    // ...
}
```

### 陷阱 2:异常吞掉关键信息

```csharp
// ❌ 吞掉细节,排查困难
catch (Exception) { return Results.Problem(); }

// ✅ 记录 + 设置 OTel 状态
catch (Exception ex)
{
    logger.LogError(ex, "订单创建失败 {@Command}", cmd);
    Activity.Current?.SetStatus(ActivityStatusCode.Error, ex.Message);
    throw; // 重新抛出,让中间件处理
}
```

### 陷阱 3:错误信息泄露内部细节

```csharp
// ❌ 暴露 SQL
catch (DbUpdateException ex)
{
    return Results.Problem(ex.InnerException?.Message); // ← 用户看到 SQL 错误
}

// ✅ 友好提示 + 详细日志
catch (DbUpdateException ex)
{
    logger.LogError(ex, "数据库更新失败");
    throw new AppException(500, "db_error", "保存失败,请稍后再试。");
}
```

### 陷阱 4:校验错误未聚合

```csharp
// ❌ 一次只报一个错误,用户改 3 次才能通过
if (cmd.Quantity <= 0) throw new ValidationException("数量必须大于 0");
if (cmd.CustomerId == Guid.Empty) throw new ValidationException("客户不能为空");
if (cmd.ShippingAddress is null) throw new ValidationException("地址不能为空");

// ✅ 聚合一次性返回
var errors = new Dictionary<string, string[]>();
if (cmd.Quantity <= 0) errors["quantity"] = new[] { "数量必须大于 0" };
if (cmd.CustomerId == Guid.Empty) errors["customerId"] = new[] { "客户不能为空" };
if (cmd.ShippingAddress is null) errors["shippingAddress"] = new[] { "地址不能为空" };
if (errors.Count > 0) throw new ValidationException(errors);
```

> 注:FluentValidation 12.x 已自动聚合,见 `ValidationBehavior`。

---

## 完整示例

### 一个端点的"理想写法"

```csharp
app.MapPost("/api/v1/orders", async (
    CreateOrderRequest req,
    ISender sender,
    CancellationToken ct) =>
{
    // 1. Application Handler 返回 Result,自然走 200/4xx
    var command = new CreateOrderCommand(req.CustomerId, req.Lines, req.ShippingAddress);
    var result = await sender.Send(command, ct);

    // 2. ResultHttpExtensions 自动映射 Error → HTTP
    return result.IsSuccess
        ? Results.Created($"/api/v1/orders/{result.Value}", new { id = result.Value })
        : result.Error.ToHttpResult();
});
```

**没有任何 try/catch,没有任何 `Results.Problem()`**——所有失败由中间件 + ResultHttpExtensions 统一处理。

### 完整链路

```
Handler 抛 NotFoundException
   ↓
ExceptionHandlingMiddleware 捕获
   ↓
格式化为 ProblemDetails (404)
   ↓
写入 traceId 到 body
   ↓
记录 OTel Error
   ↓
返回客户端
```

---

## 进阶:全局错误码字典

为前端提供一份稳定的"错误码字典",例如 `docs/errors.md`:

```markdown
| 错误码 | HTTP | 含义 | 客户端处理 |
|--------|------|------|-----------|
| `order.not_found` | 404 | 订单不存在 | Toast 提示 |
| `order.invalid_status` | 409 | 状态机不允许 | 重新加载订单 |
| `inventory.insufficient` | 409 | 库存不足 | 提示减少数量 |
| `validation_failed` | 400 | 字段错误 | 高亮对应输入框 |
| `idempotency_conflict` | 409 | 幂等键重复 | 检查本地缓存 |
| `internal_error` | 500 | 服务异常 | 上报 traceId + 通用 Toast |
```

---

## 相关文档

- [Result 模式](./PATTERNS.md#result-模式)
- [Middleware 顺序](./BEST-PRACTICES.md#中间件顺序)
- [OpenTelemetry 配置](./OBSERVABILITY.md)
- [FluentValidation 集成](./PATTERNS.md#fluentvalidation)

---

**Made with ❤️ by DDDJNet Contributors**  
最后更新:2026-08-08
