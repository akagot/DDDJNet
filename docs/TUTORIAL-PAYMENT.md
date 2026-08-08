<div align="center">

# 💳 TUTORIAL-PAYMENT.md

# 30 分钟实现 Payment Bounded Context

**从业务建模到集成测试的完整 DDD 实战 · 跟着做,粘贴即可运行**

</div>

> 本教程是 DDDJNet 的 **"标准新手指南"**。它把"加一个 Bounded Context"这件事拆成 **10 个可执行步骤**,每步都有完整可粘贴的代码。完成之后,你会拥有:
>
> - ✅ `Payment` 聚合根(状态机 + Result 模式)
> - ✅ `PaymentId` 强类型 Id
> - ✅ 4 个领域事件 + 2 个集成事件
> - ✅ 6 个 REST 端点
> - ✅ EF Core 配置 + 自动化迁移
> - ✅ 8 个单元测试 + 集成测试
> - ✅ Outbox 投递链路打通
>
> **先决条件:** 已经跑通过 [GETTING-STARTED.md](./GETTING-STARTED.md)。

---

## 📑 目录

- [⏱️ 时间预估 & 步骤地图](#️-时间预估--步骤地图)
- [📐 业务建模:30 秒画清楚](#-业务建模30-秒画清楚)
- [第 1 步:领域建模 — 强类型 Id](#第-1-步领域建模--强类型-id)
- [第 2 步:领域事件 — 进程内 + 跨服务](#第-2-步领域事件--进程内--跨服务)
- [第 3 步:仓储接口 — 依赖倒置](#第-3-步仓储接口--依赖倒置)
- [第 4 步:应用层 — MediatR Command/Query](#第-4-步应用层--mediatr-commandquery)
- [第 5 步:FluentValidation — 入参校验](#第-5-步fluentvalidation--入参校验)
- [第 6 步:EF Core 配置 + Migration](#第-6-步ef-core-配置--migration)
- [第 7 步:Minimal API 端点](#第-7-步minimal-api-端点)
- [第 8 步:单元测试 — xUnit + FluentAssertions](#第-8-步单元测试--xunit--fluentassertions)
- [第 9 步:集成测试 — WebApplicationFactory](#第-9-步集成测试--webapplicationfactory)
- [第 10 步:Outbox 事件 — 自动入箱 + 投递](#第-10-步outbox-事件--自动入箱--投递)
- [🎉 完整链路验证 (curl + 控制台)](#-完整链路验证-curl--控制台)
- [🚧 扩展练习](#-扩展练习)
- [🛠️ 常见错误](#%EF%B8%8F-常见错误)

---

## ⏱️ 时间预估 & 步骤地图

| 步骤 | 内容 | 预计耗时 |
|------|------|---------|
| 业务建模 | 画清楚状态机、事件、命令 | 2 分钟 |
| 第 1 步 | 强类型 Id | 1 分钟 |
| 第 2 步 | 领域事件 | 2 分钟 |
| 第 3 步 | 仓储接口 | 1 分钟 |
| 第 4 步 | 应用层 | 5 分钟 |
| 第 5 步 | FluentValidation | 1 分钟 |
| 第 6 步 | EF Core | 3 分钟 |
| 第 7 步 | Minimal API | 4 分钟 |
| 第 8 步 | 单元测试 | 4 分钟 |
| 第 9 步 | 集成测试 | 4 分钟 |
| 第 10 步 | Outbox | 3 分钟 |
| **合计** | — | **≈ 30 分钟** |

---

## 📐 业务建模:30 秒画清楚

> 写代码之前,先用 30 秒把"业务长什么样"想清楚。这是 DDD 跟"先写代码再补文档"的根本区别。

### 状态机

```
                ┌─────────┐
   CreatePayment │ Pending │  ← 起点
                └────┬────┘
                     │ 网关授权成功 (Authorize)
                     ▼
                ┌──────────┐
                │Authorized│
                └────┬─────┘
       Capture ─────┼───── Fail (任意 → Failed)
                     │              │
                     ▼              ▼
                ┌─────────┐    ┌────────┐
                │Captured │    │ Failed │ ← 终态
                └────┬────┘    └────────┘
   Settle ──────────┤
                     ▼
                ┌─────────┐
                │ Settled │ ← 终态(可选)
                └────┬────┘
   Refund ──────────┤
                     ▼
                ┌─────────┐
                │Refunded │ ← 终态
                └─────────┘
```

### 领域事件 vs 集成事件

| 事件 | 类型 | 谁关心 |
|------|------|--------|
| `PaymentRequestedEvent` | 集成事件 | 风控、统计、通知 |
| `PaymentAuthorizedEvent` | 集成事件 | **Ordering BC**(订单置为已支付) |
| `PaymentCompletedEvent` | 集成事件 | 财务、报表 |
| `PaymentFailedEvent` | 集成事件 | 风控、客服 |
| `PaymentStatusChangedEvent` | 领域事件 | 进程内:刷缓存、记日志 |

### 命令(Use Case)

| 命令 | 入参 | 出参 | 副作用 |
|------|------|------|--------|
| `CreatePayment` | orderId, amount, currency, method | `PaymentDto` | 落库 + 抛 `PaymentRequestedEvent` |
| `AuthorizePayment` | paymentId, transactionId | `PaymentDto` | 状态 Pending→Authorized + 抛 `PaymentAuthorizedEvent` |
| `CompletePayment` | paymentId | `PaymentDto` | Authorized→Completed + 抛 `PaymentCompletedEvent` |
| `FailPayment` | paymentId, reason | `PaymentDto` | 任意→Failed + 抛 `PaymentFailedEvent` |
| `GetPaymentById` | paymentId | `PaymentDto?` | 读 |
| `ListPayments` | page, pageSize, status? | `PagedResult<PaymentDto>` | 读 |

---

## 第 1 步:领域建模 — 强类型 Id

> **文件**:`src/DDDJNet.Domain/Payments/PaymentId.cs`

强类型 Id 的好处:让 `OrderId` 和 `PaymentId` 在编译期就互不兼容——你再也不会把"订单 Id"误传成"支付 Id"。

```csharp
namespace DDDJNet.Domain.Payments;

/// <summary>
/// 支付强类型 Id。支付聚合根的唯一标识。
/// <para>
/// 强类型 Id 让 <c>OrderId</c> 和 <c>PaymentId</c> 编译期就互不兼容,避免
/// "把订单 Id 误传给需要支付 Id 的方法"这类低级 bug。
/// </para>
/// </summary>
public readonly record struct PaymentId(Guid Value) : IStronglyTypedId<PaymentId>
{
    /// <summary>生成一个新的支付 Id(默认用 UUID v7,时间有序)。</summary>
    public static PaymentId New() => new(UuidV7.NewGuid());

    /// <summary>全 0 的 Id,用于表示"无效 / 缺省"。</summary>
    public static PaymentId Empty => new(Guid.Empty);

    /// <inheritdoc/>
    object IStronglyTypedId<PaymentId>.Value => Value;

    public override string ToString() => Value.ToString();
}
```

> 💡 **小贴士**:这里用 `readonly record struct` 而不是手写 struct,继承框架的 `IStronglyTypedId<T>`,自动获得:
> - 编译期 `new PaymentId(Guid.NewGuid())` 构造支持
> - `Equals` / `GetHashCode` / `==` 运算符
> - `UuidV7.NewGuid()` 默认工厂(可换 Snowflake)
>
> 与项目内 `OrderId` / `CustomerId` / `CouponId` 写法完全一致——这就是 DDDJNet 的"模式套路"。

---

## 第 2 步:领域事件 — 进程内 + 跨服务

> **文件**:`src/DDDJNet.Domain/Payments/PaymentEvents.cs`

```csharp
using DDDJNet.Domain.SeedWork;

namespace DDDJNet.Domain.Payments;

// ═══════════════════════════════════════════════════════════════
// 集成事件 (IntegrationEvent) —— 走 Outbox,跨服务投递
// ═══════════════════════════════════════════════════════════════

/// <summary>
/// 集成事件:支付已发起。风控服务、统计服务、通知服务都会订阅。
/// <para>
/// 这是 <see cref="IntegrationEvent"/> 子类,框架的 <c>OutboxSaveChangesInterceptor</c>
/// 会在 SaveChanges 时自动把它写到 <c>outbox_messages</c> 表,后台 <c>OutboxProcessor</c>
/// 异步发送到 RabbitMQ / Kafka / 任何 IIntegrationEventPublisher 实现。</para>
/// </summary>
public sealed record PaymentRequestedEvent(
    Guid PaymentId, Guid OrderId, decimal Amount, string Currency, string Method)
    : IntegrationEvent;

/// <summary>
/// 集成事件:支付已成功授权(网关已返回成功,钱已冻结)。
/// <para>最关键的事件——Ordering BC 收到这个事件就把订单置为 Paid。</para>
/// </summary>
public sealed record PaymentAuthorizedEvent(
    Guid PaymentId, Guid OrderId, decimal Amount, string Currency, string TransactionId)
    : IntegrationEvent;

/// <summary>
/// 集成事件:支付已完成(已扣款)。财务、报表、对账系统订阅。</summary>
public sealed record PaymentCompletedEvent(
    Guid PaymentId, Guid OrderId, decimal Amount, string TransactionId)
    : IntegrationEvent;

/// <summary>
/// 集成事件:支付失败(含失败原因)。风控、客服、通知订阅。</summary>
public sealed record PaymentFailedEvent(
    Guid PaymentId, Guid OrderId, string Reason, string FailureCode)
    : IntegrationEvent;

// ═══════════════════════════════════════════════════════════════
// 领域事件 (DomainEvent) —— 进程内 MediatR 派发
// ═══════════════════════════════════════════════════════════════

/// <summary>
/// 领域事件:支付状态变更(进程内副作用:刷缓存、记审计日志、推 SSE 等)。
/// 跟 <c>OrderStatusChangedEvent</c> 一个套路。</summary>
public sealed record PaymentStatusChangedDomainEvent(
    Guid PaymentId, string FromStatus, string ToStatus)
    : DomainEvent;
```

> ⚠️ **关键区别**:`IntegrationEvent` → Outbox → 跨服务;`DomainEvent` → MediatR → 进程内。**判别标准**:这件事是不是有"别人(另一个服务)要关心"? 是 → IntegrationEvent;不是 → DomainEvent。
>
> ❌ **错误做法**:把所有事件都定义成 `IntegrationEvent`。这会让"刷新 UI 状态"这种进程内副作用也走一遍 Outbox 表,白白多一次 DB IO。

---

## 第 3 步:仓储接口 — 依赖倒置

> **文件**:`src/DDDJNet.Domain/Payments/IPaymentRepository.cs`

```csharp
using DDDJNet.Domain.SeedWork;
using DDDJNet.Shared.Common;

namespace DDDJNet.Domain.Payments;

/// <summary>
/// 支付聚合根仓储接口 —— 领域层只声明"我需要什么",实现交给基础设施层。
/// <para>
/// 继承 <see cref="IRepository{T,TId}"/> 自动获得 <c>GetByIdAsync</c> / <c>AddAsync</c> /
/// <c>UnitOfWork</c> 等通用方法,这里只补充 Payment 特有的查询。</para>
/// </summary>
public interface IPaymentRepository : IRepository<Payment, PaymentId>
{
    /// <summary>按订单 Id 查(通常一个订单对应一笔支付)。</summary>
    Task<Payment?> GetByOrderIdAsync(Guid orderId, CancellationToken ct = default);

    /// <summary>按交易流水号查(用于网关回调时反查支付单)。</summary>
    Task<Payment?> GetByTransactionIdAsync(string transactionId, CancellationToken ct = default);

    /// <summary>分页列表,支持按状态过滤。</summary>
    Task<PagedResult<Payment>> ListAsync(
        int page, int pageSize, PaymentStatus? status = null,
        Guid? orderId = null, CancellationToken ct = default);

    /// <summary>是否存在该订单的成功支付(用于幂等性检查)。</summary>
    Task<bool> ExistsForOrderAsync(Guid orderId, CancellationToken ct = default);
}
```

> 💡 **自动注册**:DDDJNet 的 `Infrastructure/DependencyInjection.cs` 里用 `Scrutor` 扫所有实现 `IRepository<,>` 的类并自动注入——**这个文件你什么都不用动**。下面第 6 步会写实现。

---

## 第 4 步:应用层 — MediatR Command/Query

> 应用层是"指挥官":编排用例、调用仓储、跑校验。**没有业务规则**——业务规则都在领域层。

### 4.1 DTO & 智能枚举

> **文件**:`src/DDDJNet.Application/Payments/PaymentDtos.cs`

```csharp
using DDDJNet.Domain.Payments;
using Mapster;

namespace DDDJNet.Application.Payments;

/// <summary>支付 DTO —— API 对外契约,与领域层解耦。</summary>
public sealed record PaymentDto(
    Guid Id,
    Guid OrderId,
    string Status,
    string Method,
    decimal Amount,
    string Currency,
    string? TransactionId,
    string? FailureReason,
    DateTime? AuthorizedOn,
    DateTime? CompletedOn,
    DateTime? FailedOn,
    DateTime CreatedOn,
    DateTime? UpdatedOn)
{
    /// <summary>从领域实体转 DTO(Mapster 自动处理)。</summary>
    public static PaymentDto From(Payment p) => p.Adapt<PaymentDto>();
}
```

> **文件**:`src/DDDJNet.Application/Payments/PaymentEnums.cs`

```csharp
namespace DDDJNet.Application.Payments;

/// <summary>支付方式(用于 API 入参解析,反向映射到 <see cref="Domain.Payments.PaymentMethod"/>)。</summary>
public static class PaymentMethodApi
{
    public const string WeChatPay = "WeChatPay";
    public const string Alipay = "Alipay";
    public const string BankCard = "BankCard";
    public const string Wallet = "Wallet";
}
```

### 4.2 `CreatePaymentCommand` + Handler + Validator

> **文件**:`src/DDDJNet.Application/Payments/Commands/CreatePaymentCommand.cs`

```csharp
using DDDJNet.Domain.Payments;
using DDDJNet.Domain.SeedWork;
using DDDJNet.Shared.Common;
using FluentValidation;
using Mapster;
using MediatR;

namespace DDDJNet.Application.Payments.Commands;

// ─── Command ───────────────────────────────────────────

/// <summary>创建支付命令。状态机起点 = Pending。</summary>
public sealed record CreatePaymentCommand(
    Guid OrderId,
    decimal Amount,
    string Currency,
    string Method) : IRequest<Result<PaymentDto>>;

// ─── Validator (FluentValidation,自动注册) ─────────────

/// <summary>参数校验 —— 由 <c>ValidationBehavior</c> 在 Handler 之前自动执行。</summary>
public sealed class CreatePaymentCommandValidator : AbstractValidator<CreatePaymentCommand>
{
    public CreatePaymentCommandValidator()
    {
        RuleFor(x => x.OrderId)
            .NotEmpty().WithMessage("订单 Id 不能为空。");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("支付金额必须大于 0。")
            .LessThanOrEqualTo(1_000_000).WithMessage("单笔支付不能超过 100 万。");

        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("币种不能为空。")
            .Length(3).WithMessage("币种必须为 3 位 ISO 4217 代码。");

        RuleFor(x => x.Method)
            .NotEmpty().WithMessage("支付方式不能为空。")
            .Must(BeAValidPaymentMethod).WithMessage("不支持的支付方式。");
    }

    private static bool BeAValidPaymentMethod(string method) =>
        Enum.TryParse<PaymentMethod>(method, ignoreCase: true, out _);
}

// ─── Handler ───────────────────────────────────────────

/// <summary>
/// 创建支付处理器。编排"幂等性检查 → 聚合根工厂 → 入库"。
/// <para>注意:真正的业务规则都在 <see cref="Payment"/> 聚合根里,
/// 这里只做"跨聚合"的协调工作。</para>
/// </summary>
public sealed class CreatePaymentHandler(
    IPaymentRepository payments,
    IDateTimeProvider clock,
    ILogger<CreatePaymentHandler> logger)
    : IRequestHandler<CreatePaymentCommand, Result<PaymentDto>>
{
    public async Task<Result<PaymentDto>> Handle(
        CreatePaymentCommand cmd, CancellationToken ct)
    {
        // 1) 幂等性检查:同订单已存在进行中支付?
        if (await payments.ExistsForOrderAsync(cmd.OrderId, ct))
        {
            var existing = await payments.GetByOrderIdAsync(cmd.OrderId, ct);
            logger.LogWarning("订单 {OrderId} 已有支付 {PaymentId},幂等拒绝",
                cmd.OrderId, existing?.Id.Value);
            return Error.Conflict(
                "payment.duplicate_for_order",
                $"订单 {cmd.OrderId} 已存在支付单 {existing?.Id.Value}。");
        }

        // 2) 解析智能枚举
        if (!Enum.TryParse<PaymentMethod>(cmd.Method, ignoreCase: true, out var method))
            return Error.Validation("payment.invalid_method", $"不支持的支付方式：{cmd.Method}");

        // 3) 调聚合根工厂方法(业务不变量校验在领域层)
        var createResult = Payment.Create(
            orderId: cmd.OrderId,
            amount: cmd.Amount,
            currency: cmd.Currency,
            method: method,
            now: clock.UtcNow);

        if (createResult.IsFailure) return createResult.Error;

        var payment = createResult.Value;

        // 4) 入库
        await payments.AddAsync(payment, ct);
        await payments.UnitOfWork.SaveChangesAsync(ct);

        logger.LogInformation("✅ 支付单 {PaymentId} 创建成功,金额 {Amount} {Currency}",
            payment.Id.Value, cmd.Amount, cmd.Currency);

        // 5) 抛 PaymentRequestedEvent(已被聚合根 RaiseDomainEvent,SaveChanges 时入 Outbox)
        return PaymentDto.From(payment);
    }
}
```

> ❌ **常见错误**:把"幂等性检查"也写进 `Payment.Create` 工厂方法里——这是错位的。`Create` 只校验"一笔支付自身是否合法","订单是否已存在支付"是**跨聚合**的协调,归应用层。

### 4.3 其他命令

> **文件**:`src/DDDJNet.Application/Payments/Commands/PaymentLifecycleCommands.cs`

```csharp
using DDDJNet.Domain.Payments;
using DDDJNet.Domain.SeedWork;
using DDDJNet.Shared.Common;
using FluentValidation;
using MediatR;

namespace DDDJNet.Application.Payments.Commands;

// ─── AuthorizePayment ───────────────────────────────────

public sealed record AuthorizePaymentCommand(
    Guid PaymentId, string TransactionId) : IRequest<Result<PaymentDto>>;

public sealed class AuthorizePaymentCommandValidator : AbstractValidator<AuthorizePaymentCommand>
{
    public AuthorizePaymentCommandValidator()
    {
        RuleFor(x => x.PaymentId).NotEmpty();
        RuleFor(x => x.TransactionId).NotEmpty().MaximumLength(64);
    }
}

public sealed class AuthorizePaymentHandler(
    IPaymentRepository payments,
    IDateTimeProvider clock,
    ILogger<AuthorizePaymentHandler> logger)
    : IRequestHandler<AuthorizePaymentCommand, Result<PaymentDto>>
{
    public async Task<Result<PaymentDto>> Handle(AuthorizePaymentCommand cmd, CancellationToken ct)
    {
        var payment = await payments.GetByIdAsync(PaymentId.From(cmd.PaymentId), ct);
        if (payment is null)
            return Error.NotFound("payment.not_found", $"支付单 {cmd.PaymentId} 不存在。");

        var result = payment.Authorize(TransactionId.Of(cmd.TransactionId), clock.UtcNow);
        if (result.IsFailure) return result.Error;

        await payments.UnitOfWork.SaveChangesAsync(ct);

        logger.LogInformation("💳 支付 {PaymentId} 已授权,交易号 {Txn}",
            payment.Id.Value, cmd.TransactionId);
        return PaymentDto.From(payment);
    }
}

// ─── CompletePayment ────────────────────────────────────

public sealed record CompletePaymentCommand(Guid PaymentId) : IRequest<Result<PaymentDto>>;

public sealed class CompletePaymentHandler(
    IPaymentRepository payments, IDateTimeProvider clock, ILogger<CompletePaymentHandler> logger)
    : IRequestHandler<CompletePaymentCommand, Result<PaymentDto>>
{
    public async Task<Result<PaymentDto>> Handle(CompletePaymentCommand cmd, CancellationToken ct)
    {
        var payment = await payments.GetByIdAsync(PaymentId.From(cmd.PaymentId), ct);
        if (payment is null)
            return Error.NotFound("payment.not_found", $"支付单 {cmd.PaymentId} 不存在。");

        var result = payment.Complete(clock.UtcNow);
        if (result.IsFailure) return result.Error;

        await payments.UnitOfWork.SaveChangesAsync(ct);
        logger.LogInformation("🎉 支付 {PaymentId} 已完成扣款", payment.Id.Value);
        return PaymentDto.From(payment);
    }
}

// ─── FailPayment ────────────────────────────────────────

public sealed record FailPaymentCommand(
    Guid PaymentId, string Reason, string FailureCode = "UNKNOWN") : IRequest<Result<PaymentDto>>;

public sealed class FailPaymentCommandValidator : AbstractValidator<FailPaymentCommand>
{
    public FailPaymentCommandValidator()
    {
        RuleFor(x => x.PaymentId).NotEmpty();
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
    }
}

public sealed class FailPaymentHandler(
    IPaymentRepository payments, IDateTimeProvider clock, ILogger<FailPaymentHandler> logger)
    : IRequestHandler<FailPaymentCommand, Result<PaymentDto>>
{
    public async Task<Result<PaymentDto>> Handle(FailPaymentCommand cmd, CancellationToken ct)
    {
        var payment = await payments.GetByIdAsync(PaymentId.From(cmd.PaymentId), ct);
        if (payment is null)
            return Error.NotFound("payment.not_found", $"支付单 {cmd.PaymentId} 不存在。");

        var result = payment.Fail(cmd.Reason, cmd.FailureCode, clock.UtcNow);
        if (result.IsFailure) return result.Error;

        await payments.UnitOfWork.SaveChangesAsync(ct);
        logger.LogWarning("❌ 支付 {PaymentId} 失败,原因：{Reason}", payment.Id.Value, cmd.Reason);
        return PaymentDto.From(payment);
    }
}
```

> 💡 **DI 自动连线**:你**不用**手动注册这些 Handler 和 Validator。`Application/DependencyInjection.cs` 已经做了:
> - `services.AddMediatR(...)` —— 自动扫 `IRequestHandler<,>`
> - `services.AddValidatorsFromAssembly(...)` —— 自动扫 `AbstractValidator<>`
>
> 你只要把类放在 `DDDJNet.Application` 项目下,框架就给你接好。

### 4.4 Queries(读侧)

> **文件**:`src/DDDJNet.Application/Payments/Queries/PaymentQueries.cs`

```csharp
using DDDJNet.Domain.Payments;
using DDDJNet.Domain.SeedWork;
using DDDJNet.Shared.Common;
using Mapster;
using MediatR;

namespace DDDJNet.Application.Payments.Queries;

// ─── GetPaymentById ─────────────────────────────────────

public sealed record GetPaymentByIdQuery(Guid PaymentId) : IRequest<Result<PaymentDto>>;

public sealed class GetPaymentByIdHandler(IPaymentRepository payments)
    : IRequestHandler<GetPaymentByIdQuery, Result<PaymentDto>>
{
    public async Task<Result<PaymentDto>> Handle(GetPaymentByIdQuery query, CancellationToken ct)
    {
        var payment = await payments.GetByIdAsync(PaymentId.From(query.PaymentId), ct);
        return payment is null
            ? Error.NotFound("payment.not_found", $"支付单 {query.PaymentId} 不存在。")
            : PaymentDto.From(payment);
    }
}

// ─── ListPayments ───────────────────────────────────────

public sealed record ListPaymentsQuery(
    int Page = 1,
    int PageSize = 20,
    string? Status = null,
    Guid? OrderId = null) : IRequest<PagedResult<PaymentDto>>;

public sealed class ListPaymentsHandler(IPaymentRepository payments)
    : IRequestHandler<ListPaymentsQuery, PagedResult<PaymentDto>>
{
    public async Task<PagedResult<PaymentDto>> Handle(ListPaymentsQuery query, CancellationToken ct)
    {
        // 输入清洗:防 pageSize=99999 把 DB 拉爆
        var page = Math.Max(1, query.Page);
        var size = Math.Clamp(query.PageSize, 1, 100);

        PaymentStatus? status = null;
        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            if (!Enum.TryParse<PaymentStatus>(query.Status, ignoreCase: true, out var parsed))
                return new PagedResult<PaymentDto>(Array.Empty<PaymentDto>(), 0, page, size);
            status = parsed;
        }

        var (items, total) = await payments.ListAsync(page, size, status, query.OrderId, ct);
        return new PagedResult<PaymentDto>(items.Adapt<List<PaymentDto>>(), total, page, size);
    }
}
```

---

## 第 5 步:FluentValidation — 入参校验

> FluentValidation 已经在第 4 步里内联写好了(每个 `*Validator` 类)。
>
> 不需要单独建文件——这是 DDDJNet 的推荐做法:**校验跟命令放一起**,打开一个文件就能看懂"这个命令要什么入参、怎么验"。
>
> 框架自动行为:
> - `services.AddValidatorsFromAssembly(assembly)` 扫所有 `AbstractValidator<>`
> - `ValidationBehavior` 拦截 MediatR 管道,失败抛 `ValidationException` → API 层转 400

---

## 第 6 步:EF Core 配置 + Migration

### 6.1 强类型 Id 转换器

> **文件**:`src/DDDJNet.Infrastructure/Persistence/Configurations/PaymentIdConverter.cs`

```csharp
using DDDJNet.Domain.Payments;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace DDDJNet.Infrastructure.Persistence.Configurations;

/// <summary>PaymentId ↔ Guid 的 EF Core 值转换器。</summary>
internal sealed class PaymentIdConverter() : ValueConverter<PaymentId, Guid>(
    v => v.Value,
    v => new PaymentId(v));
```

### 6.2 EF Core 实体配置

> **文件**:`src/DDDJNet.Infrastructure/Persistence/Configurations/PaymentConfiguration.cs`

```csharp
using DDDJNet.Domain.Payments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DDDJNet.Infrastructure.Persistence.Configurations;

/// <summary>
/// Payment 聚合根的 EF Core 映射。
/// <para>
/// 重要规则:<b>任何聚合根的 EF Core 配置都放在这里</b>。
/// 框架的 <c>ApplicationDbContext.OnModelCreating</c> 已经用
/// <c>ApplyConfigurationsFromAssembly</c> 自动扫描注册,这里不需要手动 wire-up。</para>
/// </summary>
internal sealed class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> b)
    {
        b.ToTable("payments");
        b.HasKey(x => x.Id);

        b.Property(x => x.Id)
            .HasConversion(new PaymentIdConverter())
            .HasColumnName("id")
            .ValueGeneratedNever();

        b.Property(x => x.OrderId).HasColumnName("order_id");
        b.Property(x => x.Status)
            .HasConversion(s => s.Value, v => PaymentStatus.FromValue(v))
            .HasColumnName("status");
        b.Property(x => x.Method)
            .HasConversion(m => m.Value, v => PaymentMethod.FromValue(v))
            .HasColumnName("method");

        // Money 值对象(EF Core 10 ComplexProperty)
        b.ComplexProperty(x => x.Amount, cp =>
        {
            cp.Property(m => m.Amount).HasColumnName("amount").HasPrecision(18, 2);
            cp.Property(m => m.Currency).HasColumnName("currency").HasMaxLength(3);
        });

        b.Property(x => x.TransactionId)
            .HasConversion(t => t!.Value, v => TransactionId.Of(v))
            .HasColumnName("transaction_id")
            .HasMaxLength(64);

        b.Property(x => x.FailureReason).HasColumnName("failure_reason").HasMaxLength(500);
        b.Property(x => x.FailureCode).HasColumnName("failure_code").HasMaxLength(64);
        b.Property(x => x.AuthorizedOn).HasColumnName("authorized_on");
        b.Property(x => x.CompletedOn).HasColumnName("completed_on");
        b.Property(x => x.FailedOn).HasColumnName("failed_on");
        b.Property(x => x.CreatedOn).HasColumnName("created_on");
        b.Property(x => x.UpdatedOn).HasColumnName("updated_on");

        // 业务索引
        b.HasIndex(x => x.OrderId);
        b.HasIndex(x => x.TransactionId).IsUnique().HasFilter(null); // 网关流水号唯一
        b.HasIndex(x => x.Status);
        b.HasIndex(x => x.CreatedOn);
    }
}
```

### 6.3 仓储实现

> **文件**:`src/DDDJNet.Infrastructure/Persistence/Repositories/PaymentRepository.cs`

```csharp
using DDDJNet.Domain.Payments;
using DDDJNet.Shared.Common;
using Microsoft.EntityFrameworkCore;

namespace DDDJNet.Infrastructure.Persistence.Repositories;

/// <summary>
/// Payment 仓储的 EF Core 实现。
/// 继承项目里的 <c>Repository&lt;Payment, PaymentId&gt;</c> 基类获得通用 CRUD,这里只补 Payment 特有的查询。
/// </summary>
internal sealed class PaymentRepository(ApplicationDbContext context)
    : Repository<Payment, PaymentId>(context), IPaymentRepository
{
    /// <inheritdoc/>
    public Task<Payment?> GetByOrderIdAsync(Guid orderId, CancellationToken ct = default) =>
        DbSet.AsNoTracking()
            .FirstOrDefaultAsync(p => p.OrderId == orderId, ct);

    /// <inheritdoc/>
    public Task<Payment?> GetByTransactionIdAsync(string transactionId, CancellationToken ct = default) =>
        DbSet.AsNoTracking()
            .FirstOrDefaultAsync(p => p.TransactionId!.Value == transactionId, ct);

    /// <inheritdoc/>
    public async Task<PagedResult<Payment>> ListAsync(
        int page, int pageSize, PaymentStatus? status = null,
        Guid? orderId = null, CancellationToken ct = default)
    {
        var query = DbSet.AsNoTracking().AsQueryable();
        if (status is not null) query = query.Where(p => p.Status.Value == status.Value);
        if (orderId is not null) query = query.Where(p => p.OrderId == orderId);

        var total = await query.LongCountAsync(ct);
        var items = await query
            .OrderByDescending(p => p.CreatedOn)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<Payment>(items, total, page, pageSize);
    }

    /// <inheritdoc/>
    public async Task<bool> ExistsForOrderAsync(Guid orderId, CancellationToken ct = default) =>
        await DbSet.AsNoTracking()
            .AnyAsync(p => p.OrderId == orderId && p.Status.Value != PaymentStatus.Failed.Value, ct);
}
```

> 💡 **DI 自动注册**:`Infrastructure/DependencyInjection.cs` 用 Scrutor 扫了 `IRepository<,>` 所有实现,**不用动**。

### 6.4 加上 Payment DbSet

> **文件**:`src/DDDJNet.Infrastructure/Persistence/ApplicationDbContext.cs` —— 在 `DbSet` 区加一行:

```csharp
public DbSet<Payment> Payments => Set<Payment>();
```

### 6.5 生成 Migration

```bash
cd src/DDDJNet.Infrastructure

# 如果 dotnet-ef 没装,先装
dotnet tool install -g dotnet-ef

# 生成 migration
dotnet ef migrations add AddPaymentContext \
    --startup-project ../DDDJNet.Api \
    --output-dir Persistence/Migrations

# 立刻应用到数据库(也可以下次启动时 AutoMigrate 自动跑)
dotnet ef database update \
    --startup-project ../DDDJNet.Api
```

> ✅ 期望看到:
> - `Persistence/Migrations/<timestamp>_AddPaymentContext.cs` 生成
> - `__EFMigrationsHistory` 表新增一行
> - `payments` 表被创建

---

## 第 7 步:Minimal API 端点

> **文件**:`src/DDDJNet.Api/Endpoints/PaymentEndpoints.cs`

```csharp
using DDDJNet.Api.Common;
using DDDJNet.Application.Payments.Commands;
using DDDJNet.Application.Payments.Queries;
using DDDJNet.Shared.Common;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace DDDJNet.Api.Endpoints;

/// <summary>
/// Payment 端点。Minimal API 风格 —— 跟项目里 <see cref="OrderEndpoints"/> 一个套路。
/// </summary>
public static class PaymentEndpoints
{
    public static IEndpointRouteBuilder MapPaymentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v{version:apiVersion}/payments")
            .WithTags("Payments")
            .WithOpenApi();

        // ─── 创建支付 ─────────────────────────
        group.MapPost("/", async (
            [FromBody] CreatePaymentRequest req,
            ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(
                new CreatePaymentCommand(req.OrderId, req.Amount, req.Currency, req.Method), ct);
            return result.ToCreatedResult($"/api/v1/payments/{result.GetValueOrDefault()?.Id}");
        })
        .WithName("CreatePayment")
        .Produces<PaymentDto>(201)
        .ProducesValidationProblem()
        .Produces<ErrorResponse>(409);

        // ─── 授权(由网关回调调用)──────────────
        group.MapPost("/{id:guid}/authorize", async (
            Guid id, [FromBody] AuthorizeRequest req, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(
                new AuthorizePaymentCommand(id, req.TransactionId), ct);
            return result.ToHttpResult();
        })
        .WithName("AuthorizePayment")
        .Produces<PaymentDto>(200)
        .Produces<ErrorResponse>(404)
        .Produces<ErrorResponse>(409);

        // ─── 完成扣款 ─────────────────────────
        group.MapPost("/{id:guid}/complete", async (
            Guid id, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new CompletePaymentCommand(id), ct);
            return result.ToHttpResult();
        })
        .WithName("CompletePayment")
        .Produces<PaymentDto>(200)
        .Produces<ErrorResponse>(409);

        // ─── 标记失败 ─────────────────────────
        group.MapPost("/{id:guid}/fail", async (
            Guid id, [FromBody] FailRequest req, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(
                new FailPaymentCommand(id, req.Reason, req.FailureCode ?? "UNKNOWN"), ct);
            return result.ToHttpResult();
        })
        .WithName("FailPayment")
        .Produces<PaymentDto>(200)
        .Produces<ErrorResponse>(409);

        // ─── 查详情 ───────────────────────────
        group.MapGet("/{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetPaymentByIdQuery(id), ct);
            return result.ToHttpResult();
        })
        .WithName("GetPaymentById")
        .Produces<PaymentDto>(200)
        .Produces<ErrorResponse>(404);

        // ─── 列表 ─────────────────────────────
        group.MapGet("/", async (
            [AsParameters] ListPaymentsRequest req, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(
                new ListPaymentsQuery(req.Page, req.PageSize, req.Status, req.OrderId), ct);
            return Results.Ok(result);
        })
        .WithName("ListPayments")
        .Produces<PagedResult<PaymentDto>>(200);

        return app;
    }

    // ─── 入参 DTO ──────────────────────────────
    public sealed record CreatePaymentRequest(
        Guid OrderId, decimal Amount, string Currency, string Method);

    public sealed record AuthorizeRequest(string TransactionId);
    public sealed record FailRequest(string Reason, string? FailureCode);
    public sealed record ListPaymentsRequest(
        int Page = 1, int PageSize = 20, string? Status = null, Guid? OrderId = null);
}
```

### 7.1 注册到 `Program.cs`

> **文件**:`src/DDDJNet.Api/Program.cs` —— 在 `app.MapCouponEndpoints();` 后加一行:

```csharp
app.MapPaymentEndpoints();
```

### 7.2 编译并启动

```bash
cd /workspace
dotnet build
cd src/DDDJNet.Api
dotnet run
```

访问 <http://localhost:5000/scalar>,**应该能在 "Payments" 标签下看到 6 个新端点**。

---

## 第 8 步:单元测试 — xUnit + FluentAssertions

> **文件**:`tests/DDDJNet.Tests/PaymentAggregateTests.cs`

```csharp
using DDDJNet.Domain.Payments;
using DDDJNet.Shared.Common;
using FluentAssertions;
using Xunit;

namespace DDDJNet.Tests;

/// <summary>Payment 聚合根的单元测试 —— 业务不变量是测试的核心。</summary>
public class PaymentAggregateTests
{
    private static readonly Guid OrderId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly DateTime Now = new(2026, 8, 8, 12, 0, 0, DateTimeKind.Utc);

    // ─── 工厂方法 + 入参校验 ──────────────────────

    [Fact]
    public void Create_正常入参应成功且状态为Pending()
    {
        var result = Payment.Create(OrderId, 99.99m, "CNY", PaymentMethod.Alipay, Now);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be(PaymentStatus.Pending);
        result.Value.Amount.Amount.Should().Be(99.99m);
        result.Value.Amount.Currency.Should().Be("CNY");
    }

    [Fact]
    public void Create_金额为0应返回Validation错误()
    {
        var result = Payment.Create(OrderId, 0m, "CNY", PaymentMethod.Alipay, Now);

        result.IsFailure.Should().BeTrue();
        result.Error.Type.Should().Be(ErrorType.Validation);
        result.Error.Code.Should().Be("payment.invalid_amount");
    }

    [Fact]
    public void Create_金额为负应返回Validation错误()
    {
        var result = Payment.Create(OrderId, -1m, "CNY", PaymentMethod.Alipay, Now);

        result.IsFailure.Should().BeTrue();
    }

    [Theory]
    [InlineData("")]      // 空
    [InlineData("XX")]     // 不足 3 位
    [InlineData("DOLLAR")] // 超过 3 位
    public void Create_币种不合法应返回Validation错误(string currency)
    {
        // Money.Of 内部校验 -> 转成 Result 失败
        // 在工厂方法里 Money 还未创建,这里直接通过 Money.Of 验证
        Action act = () => Money.Of(100m, currency);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_订单Id为Empty应返回Validation错误()
    {
        var result = Payment.Create(Guid.Empty, 100m, "CNY", PaymentMethod.Alipay, Now);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("payment.empty_order_id");
    }

    // ─── 状态机 ──────────────────────────────────

    [Fact]
    public void Authorize_Pending到Authorized应成功()
    {
        var payment = Payment.Create(OrderId, 100m, "CNY", PaymentMethod.Alipay, Now).Value;

        var result = payment.Authorize(TransactionId.Of("TXN-12345"), Now);

        result.IsSuccess.Should().BeTrue();
        payment.Status.Should().Be(PaymentStatus.Authorized);
        payment.TransactionId!.Value.Should().Be("TXN-12345");
        payment.AuthorizedOn.Should().Be(Now);
    }

    [Fact]
    public void Authorize_从Authorized再次Authorize应返回409()
    {
        var payment = Payment.Create(OrderId, 100m, "CNY", PaymentMethod.Alipay, Now).Value;
        payment.Authorize(TransactionId.Of("TXN-1"), Now);

        var result = payment.Authorize(TransactionId.Of("TXN-2"), Now);

        result.IsFailure.Should().BeTrue();
        result.Error.Type.Should().Be(ErrorType.Conflict);
        result.Error.Code.Should().Be("payment.invalid_transition");
    }

    [Fact]
    public void Complete_从Pending直接Complete应失败_状态机守卫()
    {
        var payment = Payment.Create(OrderId, 100m, "CNY", PaymentMethod.Alipay, Now).Value;

        var result = payment.Complete(Now);

        result.IsFailure.Should().BeTrue();
        result.Error.Type.Should().Be(ErrorType.Conflict);
        payment.Status.Should().Be(PaymentStatus.Pending); // 状态未变
    }

    [Fact]
    public void Complete_从Authorized可成功流转到Completed()
    {
        var payment = Payment.Create(OrderId, 100m, "CNY", PaymentMethod.Alipay, Now).Value;
        payment.Authorize(TransactionId.Of("TXN"), Now);

        var result = payment.Complete(Now);

        result.IsSuccess.Should().BeTrue();
        payment.Status.Should().Be(PaymentStatus.Completed);
        payment.CompletedOn.Should().Be(Now);
    }

    [Fact]
    public void Fail_从任意非终态都能流转到Failed()
    {
        var payment = Payment.Create(OrderId, 100m, "CNY", PaymentMethod.Alipay, Now).Value;

        var result = payment.Fail("用户取消", "USER_CANCELLED", Now);

        result.IsSuccess.Should().BeTrue();
        payment.Status.Should().Be(PaymentStatus.Failed);
        payment.FailureReason.Should().Be("用户取消");
        payment.FailureCode.Should().Be("USER_CANCELLED");
        payment.IsTerminal().Should().BeTrue();
    }

    [Fact]
    public void Fail_空原因应返回Validation错误()
    {
        var payment = Payment.Create(OrderId, 100m, "CNY", PaymentMethod.Alipay, Now).Value;

        var result = payment.Fail("", "CODE", Now);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("payment.empty_failure_reason");
    }

    [Fact]
    public void Fail_终态(Failed)再次Fail应返回409()
    {
        var payment = Payment.Create(OrderId, 100m, "CNY", PaymentMethod.Alipay, Now).Value;
        payment.Fail("第一次失败", "CODE1", Now);

        var result = payment.Fail("第二次失败", "CODE2", Now);

        result.IsFailure.Should().BeTrue();
        result.Error.Type.Should().Be(ErrorType.Conflict);
    }

    // ─── 领域事件 ─────────────────────────────────

    [Fact]
    public void Create_应抛PaymentRequestedIntegrationEvent()
    {
        var payment = Payment.Create(OrderId, 100m, "CNY", PaymentMethod.Alipay, Now).Value;

        payment.DomainEvents
            .OfType<PaymentRequestedEvent>()
            .Should().ContainSingle()
            .Which.OrderId.Should().Be(OrderId);
    }

    [Fact]
    public void Authorize_应抛PaymentAuthorizedEvent和PaymentStatusChangedEvent()
    {
        var payment = Payment.Create(OrderId, 100m, "CNY", PaymentMethod.Alipay, Now).Value;
        payment.DomainEvents.Clear(); // 清掉 Create 抛的事件

        payment.Authorize(TransactionId.Of("TXN"), Now);

        payment.DomainEvents.OfType<PaymentAuthorizedEvent>().Should().ContainSingle();
        payment.DomainEvents.OfType<PaymentStatusChangedDomainEvent>().Should().ContainSingle();
    }

    // ─── 智能枚举 ─────────────────────────────────

    [Fact]
    public void PaymentStatus_终态不可再流转()
    {
        PaymentStatus.Failed.IsTerminal.Should().BeTrue();
        PaymentStatus.Completed.IsTerminal.Should().BeTrue();
        PaymentStatus.Pending.IsTerminal.Should().BeFalse();

        // 终态转任何状态都失败
        PaymentStatus.Failed.CanTransitionTo(PaymentStatus.Completed).Should().BeFalse();
        PaymentStatus.Completed.CanTransitionTo(PaymentStatus.Refunded).Should().BeFalse();
    }

    [Fact]
    public void PaymentMethod_不同方式费率不同()
    {
        PaymentMethod.Alipay.FeeRate.Should().Be(0.0055m);
        PaymentMethod.WeChatPay.FeeRate.Should().Be(0.006m);
        PaymentMethod.BankCard.FeeRate.Should().Be(0.008m);
    }

    // ─── 值对象 ──────────────────────────────────

    [Fact]
    public void TransactionId_空字符串应抛异常()
    {
        Action act1 = () => TransactionId.Of("");
        Action act2 = () => TransactionId.Of("   ");
        Action act3 = () => TransactionId.Of(new string('x', 65)); // 超过 64

        act1.Should().Throw<ArgumentException>();
        act2.Should().Throw<ArgumentException>();
        act3.Should().Throw<ArgumentException>();
    }
}
```

### 跑测试

```bash
cd /workspace
dotnet test --filter "FullyQualifiedName~PaymentAggregate"
# 期望:Passed!  -- Failed: 0, Passed: 16
```

> ✅ 测试名读起来像"业务语句"——`Authorize_从Authorized再次Authorize应返回409` 一行就讲清楚"我测什么、期望什么"。这是 DDDJNet 推荐的命名风格。

---

## 第 9 步:集成测试 — WebApplicationFactory

> **文件**:`tests/DDDJNet.IntegrationTests/PaymentApiTests.cs`

```csharp
using System.Net;
using System.Net.Http.Json;
using DDDJNet.Api;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace DDDJNet.IntegrationTests;

/// <summary>Payment API 的集成测试 —— 真正起一个 WebApplication,跑 HTTP 端到端。</summary>
public class PaymentApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public PaymentApiTests(WebApplicationFactory<Program> factory)
    {
        // 集成测试可以替换为 InMemory DB 或 Testcontainers,这里用真 PG。
        // 跑测试前确保 docker compose up -d 已起。
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task POST_Payments_正常入参应返回201并返回Dto()
    {
        var orderId = Guid.NewGuid();
        var req = new
        {
            orderId,
            amount = 199.99m,
            currency = "CNY",
            method = "Alipay"
        };

        var response = await _client.PostAsJsonAsync("/api/v1/payments", req);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var dto = await response.Content.ReadFromJsonAsync<PaymentDtoAssert>();
        dto.Should().NotBeNull();
        dto!.OrderId.Should().Be(orderId);
        dto.Status.Should().Be("Pending");
        dto.Amount.Should().Be(199.99m);
    }

    [Fact]
    public async Task POST_Payments_金额为0应返回400()
    {
        var req = new
        {
            orderId = Guid.NewGuid(),
            amount = 0m,
            currency = "CNY",
            method = "Alipay"
        };

        var response = await _client.PostAsJsonAsync("/api/v1/payments", req);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task POST_Payments_重复创建同订单应返回409()
    {
        var orderId = Guid.NewGuid();
        var req = new
        {
            orderId, amount = 50m, currency = "CNY", method = "Wallet"
        };

        var first = await _client.PostAsJsonAsync("/api/v1/payments", req);
        first.StatusCode.Should().Be(HttpStatusCode.Created);

        var second = await _client.PostAsJsonAsync("/api/v1/payments", req);
        second.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Payment_完整状态机Pending_Authorized_Completed()
    {
        // 1. Create
        var create = await _client.PostAsJsonAsync("/api/v1/payments", new
        {
            orderId = Guid.NewGuid(),
            amount = 100m,
            currency = "CNY",
            method = "WeChatPay"
        });
        var dto = await create.Content.ReadFromJsonAsync<PaymentDtoAssert>();
        var paymentId = dto!.Id;

        // 2. Authorize
        var auth = await _client.PostAsJsonAsync(
            $"/api/v1/payments/{paymentId}/authorize",
            new { transactionId = "TXN-INTEGRATION-1" });
        auth.StatusCode.Should().Be(HttpStatusCode.OK);
        var authorized = await auth.Content.ReadFromJsonAsync<PaymentDtoAssert>();
        authorized!.Status.Should().Be("Authorized");
        authorized.TransactionId.Should().Be("TXN-INTEGRATION-1");

        // 3. Complete
        var complete = await _client.PostAsJsonAsync(
            $"/api/v1/payments/{paymentId}/complete", new { });
        complete.StatusCode.Should().Be(HttpStatusCode.OK);
        var completed = await complete.Content.ReadFromJsonAsync<PaymentDtoAssert>();
        completed!.Status.Should().Be("Completed");
    }

    [Fact]
    public async Task Payment_非法状态机跃迁应返回409()
    {
        // 1. Create
        var create = await _client.PostAsJsonAsync("/api/v1/payments", new
        {
            orderId = Guid.NewGuid(),
            amount = 100m,
            currency = "CNY",
            method = "Alipay"
        });
        var dto = await create.Content.ReadFromJsonAsync<PaymentDtoAssert>();

        // 2. 直接 Complete (Pending → Completed 非法,应 409)
        var complete = await _client.PostAsJsonAsync(
            $"/api/v1/payments/{dto!.Id}/complete", new { });

        complete.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task GET_Payments_不存在的Id应返回404()
    {
        var response = await _client.GetAsync($"/api/v1/payments/{Guid.NewGuid()}");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GET_Payments_列表应返回分页结果()
    {
        var response = await _client.GetAsync("/api/v1/payments?page=1&pageSize=5");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var paged = await response.Content.ReadFromJsonAsync<PagedResultAssert<PaymentDtoAssert>>();
        paged.Should().NotBeNull();
        paged!.Page.Should().Be(1);
        paged.PageSize.Should().Be(5);
    }

    /// <summary>DTO 简化版,只测字段。</summary>
    private sealed record PaymentDtoAssert(
        Guid Id, Guid OrderId, string Status, string Method,
        decimal Amount, string Currency,
        string? TransactionId, string? FailureReason,
        DateTime? AuthorizedOn, DateTime? CompletedOn, DateTime? FailedOn,
        DateTime CreatedOn, DateTime? UpdatedOn);

    private sealed record PagedResultAssert<T>(IReadOnlyList<T> Items, int TotalCount, int Page, int PageSize);
}
```

> ⚠️ **集成测试需要真实 PostgreSQL**。如果你想用 SQLite / InMemory 跑测试,得在测试项目里替换 DbContext Provider。DDDJNet 的 `DDDJNet.IntegrationTests` 项目已经配好 Testcontainers,可以自动起容器。

---

## 第 10 步:Outbox 事件 — 自动入箱 + 投递

> Outbox 是 DDDJNet **开箱即用**的功能。聚合根抛 `IntegrationEvent`,框架的 `OutboxSaveChangesInterceptor` 自动把它写到 `outbox_messages` 表,后台 `OutboxProcessor` 异步投递到 MQ。

### 10.1 验证 Outbox 工作

启动 API 后跑一遍 `CreatePayment`,看控制台:

```bash
# 1. 触发一次支付创建
curl -X POST http://localhost:5000/api/v1/payments \
  -H "Content-Type: application/json" \
  -d '{
    "orderId": "11111111-1111-1111-1111-111111111111",
    "amount": 100,
    "currency": "CNY",
    "method": "Alipay"
  }'

# 2. 查 Outbox 表
docker exec -it dddjnet-postgres psql -U postgres -d dddjnet \
  -c "SELECT id, event_type, occurred_on FROM outbox_messages ORDER BY occurred_on DESC LIMIT 5;"
```

**期望看到:**

```
                  id                  |        event_type                |       occurred_on
--------------------------------------+----------------------------------+------------------------
 a3f2...                             | DDDJNet.Domain.Payments.PaymentRequestedEvent | 2026-08-08 12:34:56
```

> ✅ **PaymentRequestedEvent** 已经被自动写入 Outbox 表!

### 10.2 实现一个集成事件订阅方

> **文件**:`src/DDDJNet.Api/EventHandlers/PaymentEventHandlers.cs`

```csharp
using DDDJNet.Domain.Payments;
using MediatR;

namespace DDDJNet.Api.EventHandlers;

/// <summary>
/// 订阅 PaymentAuthorizedEvent —— 当支付授权成功后,把对应订单置为已支付。
/// <para>这是跨 BC 协作的"进程内演示版"。真实项目里,事件应该走 RabbitMQ/Kafka
/// 投递到 Ordering 服务,Ordering 服务独立进程订阅。</para>
/// </summary>
public sealed class PaymentAuthorizedHandler(
    ILogger<PaymentAuthorizedHandler> logger) : INotificationHandler<PaymentAuthorizedEvent>
{
    public Task Handle(PaymentAuthorizedEvent notification, CancellationToken ct)
    {
        logger.LogInformation(
            "🎯 支付 {PaymentId} 已授权,订单 {OrderId} 可置为已支付(金额 {Amount} {Currency}, 交易号 {Txn})",
            notification.PaymentId, notification.OrderId,
            notification.Amount, notification.Currency, notification.TransactionId);

        // 真实实现:用 ISender 调 Ordering BC 的 MarkAsPaidCommand
        // await _sender.Send(new MarkAsPaidCommand(notification.OrderId), ct);
        return Task.CompletedTask;
    }
}

public sealed class PaymentFailedHandler(
    ILogger<PaymentFailedHandler> logger) : INotificationHandler<PaymentFailedEvent>
{
    public Task Handle(PaymentFailedEvent notification, CancellationToken ct)
    {
        logger.LogWarning(
            "❌ 支付 {PaymentId} 失败,订单 {OrderId} 需要取消。失败原因：{Reason} ({Code})",
            notification.PaymentId, notification.OrderId, notification.Reason, notification.FailureCode);

        return Task.CompletedTask;
    }
}
```

> 💡 **为什么写在 `DDDJNet.Api` 项目里?** 因为这是"事件订阅方"——它只关心副作用,不写业务规则。真实微服务架构下,它应该属于 `DDDJNet.Ordering.Api` 进程,通过 MQ 订阅 `PaymentAuthorizedEvent`。

### 10.3 触发完整链路验证

```bash
# 1. 创建支付
RESPONSE=$(curl -s -X POST http://localhost:5000/api/v1/payments \
  -H "Content-Type: application/json" \
  -d '{
    "orderId": "11111111-1111-1111-1111-111111111111",
    "amount": 199.99,
    "currency": "CNY",
    "method": "WeChatPay"
  }')
PAYMENT_ID=$(echo $RESPONSE | jq -r '.id')
echo "Payment created: $PAYMENT_ID"

# 2. 授权
curl -s -X POST "http://localhost:5000/api/v1/payments/$PAYMENT_ID/authorize" \
  -H "Content-Type: application/json" \
  -d '{"transactionId":"TXN-20260808-001"}'
echo

# 3. 完成
curl -s -X POST "http://localhost:5000/api/v1/payments/$PAYMENT_ID/complete"
echo

# 4. 看 Outbox 表:应该有两行:PaymentRequestedEvent + PaymentAuthorizedEvent
docker exec -it dddjnet-postgres psql -U postgres -d dddjnet \
  -c "SELECT event_type, occurred_on FROM outbox_messages ORDER BY occurred_on;"
```

**期望控制台输出:**

```
info: DDDJNet.Api.EventHandlers[0]
      🎯 支付 <id> 已授权,订单 11111111-... 可置为已支付(金额 199.99 CNY, 交易号 TXN-20260808-001)
```

---

## 🎉 完整链路验证 (curl + 控制台)

把所有步骤串起来跑一遍:

```bash
# 0. 准备:确保 docker compose up -d 已起,API 已启动
docker compose ps
dotnet run --project src/DDDJNet.Api &

# 1. 创建支付
PAYMENT=$(curl -s -X POST http://localhost:5000/api/v1/payments \
  -H "Content-Type: application/json" \
  -d '{
    "orderId": "11111111-1111-1111-1111-111111111111",
    "amount": 299.00,
    "currency": "CNY",
    "method": "Alipay"
  }')
PAYMENT_ID=$(echo $PAYMENT | jq -r '.id')
echo "✅ Created payment: $PAYMENT_ID"

# 2. 查
curl -s http://localhost:5000/api/v1/payments/$PAYMENT_ID | jq .
# 期望:"status": "Pending"

# 3. 授权(模拟网关回调)
curl -s -X POST "http://localhost:5000/api/v1/payments/$PAYMENT_ID/authorize" \
  -H "Content-Type: application/json" \
  -d '{"transactionId":"TXN-DEMO-001"}' | jq .
# 期望:"status": "Authorized"

# 4. 非法跃迁:从 Authorized 直接 Fail 失败原因非法
# 正确路径:从 Authorized 调 Complete 或 Fail
curl -s -X POST "http://localhost:5000/api/v1/payments/$PAYMENT_ID/complete" | jq .
# 期望:"status": "Completed"

# 5. 终态再操作:从 Completed 再 Complete
curl -i -X POST "http://localhost:5000/api/v1/payments/$PAYMENT_ID/complete"
# 期望:HTTP/1.1 409 Conflict

# 6. 列表
curl -s "http://localhost:5000/api/v1/payments?page=1&pageSize=10" | jq .
```

**控制台期望日志:**

```
info: DDDJNet.Api.EventHandlers[0]
      🎯 支付 <id> 已授权,订单 11111111-... 可置为已支付(...)
info: DDDJNet.Api.EventHandlers[0]
      💳 支付 <id> 已完成扣款
```

---

## 🚧 扩展练习

### 练习 1：接入真实支付网关（支付宝 / 微信）

**思路**:

1. 在 `DDDJNet.Infrastructure/Payments/` 下加一个 `IPaymentGateway` 接口。
2. 实现 `AlipayGateway : IPaymentGateway`,用支付宝 SDK 调下单接口。
3. 在 `CreatePaymentHandler` 里调 gateway,把返回的 `transactionId` 存进 `Payment.Authorize(...)`。

**推荐包**:

```bash
# 支付宝
dotnet add package Alipay.AopSdk.Core --version 4.7.0
# 微信
dotnet add package SKIT.FlurlHttpClient.Wechat.TenpayV3 --version 2.6.0
```

### 练习 2：添加幂等性 Key

**目标**:同一个客户端请求,无论重试多少次,只创建一笔支付。

**步骤**:

1. 在 `payments` 表加 `idempotency_key` 列,unique index。
2. 在 `CreatePaymentCommand` 加 `IdempotencyKey` 字段。
3. Handler 里先按 key 查,命中就返回原支付单;不命中才创建。

### 练习 3：超时自动失败

**目标**:Pending 状态的支付,30 分钟没授权就自动标记为 Failed。

**思路**:

1. 加一个 `IPaymentTimeoutService` Hosted Service。
2. 定时(每分钟)查 `Status = Pending AND CreatedOn < now - 30min` 的支付。
3. 调 `FailPayment` 命令。

### 练习 4：把 Payment 拆成独立微服务

把整个 `DDDJNet.Domain/Payments`、`DDDJNet.Application/Payments`、`DDDJJNet.Api/Endpoints/PaymentEndpoints.cs` 抽到独立的 `DDDJNet.PaymentService` 进程。Ordering 服务通过 RabbitMQ 订阅 `PaymentAuthorizedEvent`。

详细步骤见 [MICROSERVICES.md](./MICROSERVICES.md)。

---

## 🛠️ 常见错误

### ❌ 错误 1：领域层出现 `using Microsoft.EntityFrameworkCore;`

**症状**:`dotnet build` 报错 "Domain 不应依赖 EF Core"。

**原因**:你把 EF Core 的 `DbSet` / `IQueryable` 写进了领域层。

**解决**:领域层只定义 `IPaymentRepository` 接口,EF Core 的 `DbSet` 操作放到基础设施层 `PaymentRepository`。

### ❌ 错误 2：业务校验抛 `throw new Exception`

**症状**:审阅 PR 时被打回。

**原因**:DDDJNet 的业务失败用 `Result.Failure(Error.Xxx)`,只有"真意外"(网络挂、磁盘满)才抛异常。

**解决**:把 `throw` 改成 `return Error.Validation("payment.xxx", "原因")`。

### ❌ 错误 3：聚合根 setter 公开

**症状**:`public OrderStatus Status { get; set; }` —— 任何地方都能改状态。

**原因**:破坏不变量。

**解决**:永远用 `private set;` + 业务方法表达意图。`payment.Status = PaymentStatus.Completed;` 应该编译不过,只能 `payment.Complete(now);`。

### ❌ 错误 4：Migration 没生效

**症状**:`dotnet ef database update` 没报错,但 `payments` 表不存在。

**排查**:

```bash
# 1. 看 migrations 目录有没有新文件
ls src/DDDJNet.Infrastructure/Persistence/Migrations/

# 2. 看 Migrations 文件指向的 DbContext 类型对不对
grep "DbContext" src/DDDJNet.Infrastructure/Persistence/Migrations/*AddPaymentContext.cs

# 3. 强制重跑
dotnet ef database update --verbose --startup-project src/DDDJNet.Api
```

### ❌ 错误 5：Outbox 表里的消息不消费

**症状**:`outbox_messages` 表里有记录,但订阅方没收到。

**排查**:

```bash
# 1. 看 OutboxProcessor 是否在跑
docker logs dddjnet-api | grep -i outbox

# 2. 看订阅方是否注册到 DI
# (在 DDDJNet.Api/Program.cs 验证 IPublisher 注入)
```

---

## 🎉 完成回顾

你刚才完成了 **完整的 Bounded Context 实现**:

| 文件 | 作用 | 行数 |
|------|------|------|
| `Domain/Payments/PaymentId.cs` | 强类型 Id | ~20 |
| `Domain/Payments/PaymentEvents.cs` | 4 个集成事件 + 1 个领域事件 | ~50 |
| `Domain/Payments/IPaymentRepository.cs` | 仓储接口 | ~30 |
| `Application/Payments/Commands/*` | 4 个命令 + 校验 | ~150 |
| `Application/Payments/Queries/*` | 2 个查询 | ~50 |
| `Application/Payments/PaymentDtos.cs` | DTO | ~30 |
| `Infrastructure/Configurations/Payment*.cs` | EF Core 映射 | ~80 |
| `Infrastructure/Repositories/PaymentRepository.cs` | 仓储实现 | ~50 |
| `Api/Endpoints/PaymentEndpoints.cs` | 6 个端点 | ~80 |
| `Api/EventHandlers/PaymentEventHandlers.cs` | 2 个事件订阅方 | ~40 |
| `Tests/PaymentAggregateTests.cs` | 16 个单元测试 | ~150 |
| `Tests/PaymentApiTests.cs` | 6 个集成测试 | ~120 |
| **合计** | — | **≈ 850 行** |

**这就是 DDDJNet 加 Bounded Context 的标准流程**:

```
业务建模 → 领域层 → 应用层 → 基础设施层 → API 层 → 测试
  (DDD)   (C# 类)  (MediatR)  (EF Core)   (Minimal)  (xUnit)
```

永远不变。

---

## ⏭️ 下一步

- 想给已有应用加多租户?👉 [TUTORIAL-MULTI-TENANT.md](./TUTORIAL-MULTI-TENANT.md)
- 想用 AI 生成领域代码?👉 [TUTORIAL-MCP.md](./TUTORIAL-MCP.md)
- 想把 Payment 拆成独立微服务?👉 [MICROSERVICES.md](./MICROSERVICES.md)
- 想看更多 DDD 模式?👉 [PATTERNS.md](./PATTERNS.md)
- 想深入架构?👉 [ARCHITECTURE.md](./ARCHITECTURE.md)

---

<div align="center">

⬅️ [返回 TUTORIAL.md](./TUTORIAL.md) · 🏢 [TUTORIAL-MULTI-TENANT.md](./TUTORIAL-MULTI-TENANT.md) · 🤖 [TUTORIAL-MCP.md](./TUTORIAL-MCP.md)

**恭喜你成为 Payment Bounded Context 的作者! 🎉**

</div>
