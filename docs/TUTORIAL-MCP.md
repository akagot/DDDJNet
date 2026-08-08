<div align="center">

# 🤖 TUTORIAL-MCP.md

# 5 分钟接入 DDDJNet MCP Server

**让 Claude / Cursor / GitHub Copilot 变成 DDD 领域建模助手**

</div>

> 想象一下:你打开 IDE,跟 AI 说"给我生成一个 Order 聚合根,带状态机",它**直接**给你一套**符合 DDDJNet 规范**的 C# 代码——`AggregateRoot<OrderId>`、值对象、智能枚举、`Result<T>`、连单元测试模板都写好。
>
> 这就是 DDDJNet MCP Server 能做到的事。本教程**5 分钟**把它接上。

---

## 📑 目录

- [🎯 目标 & 适用场景](#-目标--适用场景)
- [⏱️ 时间预估 & 步骤地图](#️-时间预估--步骤地图)
- [📖 MCP 是什么?DDDJNet MCP Server 又是什么?](#-mcp-是什么dddjnet-mcp-server-又是什么)
- [第 1 步:确认 DDDJNet MCP Server 已发布](#第-1-步确认-dddjnet-mcp-server-已发布)
- [第 2 步:Claude Desktop 集成](#第-2-步claude-desktop-集成)
- [第 3 步:Cursor 集成](#第-3-步cursor-集成)
- [第 4 步:VS Code + GitHub Copilot 集成](#第-4-步vs-code--github-copilot-集成)
- [第 5 步:实战 1 — 用 AI 生成 Order 聚合根](#第-5-步实战-1--用-ai-生成-order-聚合根)
- [第 6 步:实战 2 — 用 AI 写单元测试](#第-6-步实战-2--用-ai-写单元测试)
- [第 7 步:实战 3 — 用 AI 审查聚合设计](#第-7-步实战-3--用-ai-审查聚合设计)
- [🛠️ 可用工具速查表](#️-可用工具速查表)
- [❓ 常见问题](#-常见问题)

---

## 🎯 目标 & 适用场景

### 业务目标

让 AI 编程助手具备"DDD 领域建模"知识,能够:

- ✅ 一句话生成符合 DDDJNet 规范的 `AggregateRoot` / `ValueObject` / `DomainEvent`
- ✅ 知道 `Result<T>` / `Error.Validation(...)` 的正确用法
- ✅ 知道 EF Core `ComplexProperty` 怎么映射值对象
- ✅ 自动生成 `FluentValidation` 校验器 + xUnit 测试
- ✅ 审查你写的聚合设计,指出违反 DDD 原则的地方

### 适用场景

| 你正在做的事 | 没有 MCP | 有 DDDJNet MCP |
|--------------|---------|----------------|
| 写新聚合 | AI 写 `public Guid Id { get; set; }`,实体变成数据袋 | AI 写 `private set;` + 工厂方法 + 状态机 |
| 改业务规则 | AI 不知道"领域不变量"概念,改了就破坏一致性 | AI 知道 "状态机由聚合守,不应绕过" |
| 加测试 | AI 写一堆 mock + Setup,但不测业务不变量 | AI 直接写"金额为 0 应拒绝"、"终态不可再流转" |
| Code Review | 同事人工看 1 小时 | AI 30 秒列出"5 处违反 DDD 原则" |

---

## ⏱️ 时间预估 & 步骤地图

| 步骤 | 内容 | 预计耗时 |
|------|------|---------|
| 第 1 步 | 确认 MCP Server 已发布 | 30 秒 |
| 第 2 步 | Claude Desktop 集成 | 1 分钟 |
| 第 3 步 | Cursor 集成 | 1 分钟 |
| 第 4 步 | VS Code + GitHub Copilot 集成 | 1 分钟 |
| 第 5 步 | 实战 1:生成 Order 聚合 | 30 秒 |
| 第 6 步 | 实战 2:写测试 | 30 秒 |
| 第 7 步 | 实战 3:Code Review | 30 秒 |
| **合计** | — | **≈ 5 分钟** |

---

## 📖 MCP 是什么?DDDJNet MCP Server 又是什么?

### MCP 是什么?

**Model Context Protocol (MCP)** 是 Anthropic 在 2024 年底开源的协议,用于让 AI 助手和外部工具/数据源标准化通信。你可以把它理解为"AI 世界的 USB-C"——只要一次接入,所有 AI 助手都能用。

到 2026 年,**MCP 已成为 AI 工具集成的"事实标准"**,Anthropic Claude、OpenAI Codex、Cursor、Continue.dev、GitHub Copilot 全部原生支持。

### DDDJNet MCP Server 是什么?

`DDDJNet.McpServer` 是一个**符合 MCP 协议的服务进程**,它把 DDDJNet 的"代码生成知识"封装成 9 个可调用的工具,任何支持 MCP 的 AI 助手都能调用它们。

```
你 (AI 助手用户)                    DDDJNet MCP Server
       │                                     │
       │  "帮我生成 Order 聚合"             │
       │  ───────────────────────────►  Tool: generate_aggregate
       │                                     │
       │                  Order.cs 全文     │
       │  ◄───────────────────────────  (符合 DDDJNet 规范)
       │                                     │
```

> 💡 **类比理解**:MCP Server 对 AI 来说就像 IDE 插件对开发者——它给 AI 装上"DDD 领域建模"的翅膀。

---

## 第 1 步:确认 DDDJNet MCP Server 已发布

DDDJNet MCP Server 随 v1.0 一同发布,作为单独的 NuGet 包:

| 包 | 用途 | 安装命令 |
|---|------|---------|
| `DDDJNet.McpServer` | MCP Server 主体(stdio 模式) | `dotnet tool install -g DDDJNet.McpServer` |

### 1.1 验证安装

```bash
# 安装工具
dotnet tool install -g DDDJNet.McpServer

# 验证
dddjnet-mcp --version
# 期望输出:DDDJNet MCP Server v1.0.0

# 列出所有可用工具
dddjnet-mcp list-tools
# 期望输出 9 个工具(详见后文)
```

> ⚠️ **如果工具未发布**:暂用源码模式。`git clone https://github.com/dddjnet/dddjnet` 然后 `dotnet run --project src/DDDJNet.McpServer`。

---

## 第 2 步:Claude Desktop 集成

Claude Desktop 是 Anthropic 官方的桌面应用,原生支持 MCP。

### 2.1 找到配置文件

| 操作系统 | 路径 |
|---------|------|
| **Windows** | `%APPDATA%\Claude\claude_desktop_config.json` |
| **macOS** | `~/Library/Application Support/Claude/claude_desktop_config.json` |
| **Linux** | `~/.config/Claude/claude_desktop_config.json` |

### 2.2 编辑配置

```json
{
  "mcpServers": {
    "dddjnet": {
      "command": "dddjnet-mcp",
      "args": [],
      "env": {
        "DDDJNET_VERSION": "1.0.0",
        "DDDJNET_LICENSE": "MIT"
      }
    }
  }
}
```

### 2.3 重启 Claude Desktop

完全退出再打开(不是最小化,是真的退出——macOS 用 `Cmd+Q`,Windows 关掉系统托盘)。

### 2.4 验证生效

打开 Claude,看左下角有没有出现一个 🔌 插头图标(表示 MCP 连接成功)。点开应该看到 "dddjnet" 工具集,含 9 个工具。

或者,直接问 Claude:

```
你:用 dddjnet 的工具,看看 generate_aggregate 是干什么的?
```

**期望输出**:Claude 应该回答 "generate_aggregate 用于生成符合 DDDJNet 规范的 AggregateRoot<TId> 子类..."。

---

## 第 3 步:Cursor 集成

Cursor 是基于 VS Code 的 AI-first IDE,MCP 支持是内置的。

### 3.1 通过 UI 添加

1. 打开 Cursor Settings (`Cmd+,` / `Ctrl+,`)
2. 搜索 "MCP"
3. 点击 "Add new MCP server"
4. 填写:
   - **Name**: `dddjnet`
   - **Type**: `stdio`
   - **Command**: `dddjnet-mcp`
5. 点击 "Add"

### 3.2 通过配置文件添加

> **文件**:`~/.cursor/mcp.json`(所有项目共享)或 `.cursor/mcp.json`(当前项目)

```json
{
  "mcpServers": {
    "dddjnet": {
      "command": "dddjnet-mcp",
      "args": []
    }
  }
}
```

### 3.3 验证生效

1. 完全重启 Cursor
2. 打开任意 `.cs` 文件
3. 打开 Composer (`Cmd+I` / `Ctrl+I`)
4. 输入: `@dddjnet list tools`

**期望输出**:Cursor 列出 9 个 DDDJNet 工具。

---

## 第 4 步:VS Code + GitHub Copilot 集成

VS Code 通过 **GitHub Copilot Chat** 的 MCP 扩展支持 MCP。

### 4.1 安装扩展

搜索并安装:
- **GitHub Copilot Chat** (官方)
- **MCP Client** (社区扩展,提供 MCP 服务器管理 UI)

### 4.2 配置 MCP 服务器

> **文件**:`%USERPROFILE%\.vscode\settings.json` (Windows) 或 `~/.config/Code/User/settings.json` (Linux)

```json
{
  "mcp.servers": {
    "dddjnet": {
      "command": "dddjnet-mcp",
      "args": []
    }
  }
}
```

或者通过 UI:

1. `Ctrl+Shift+P` → `MCP: Add Server`
2. 选择 `Command` 类型
3. 输入 `dddjnet-mcp`
4. 给它命名为 `dddjnet`
5. 选择作用域(全局 / 当前工作区)

### 4.3 验证生效

1. 重启 VS Code
2. 打开 Copilot Chat (`Ctrl+Shift+I`)
3. 输入: `@dddjnet /tools`

**期望输出**:Copilot 列出 9 个 DDDJNet 工具。

> 💡 **小贴士**:Copilot 调用 MCP 工具时,会显示"DDDJNet MCP Server is using tool..."的进度提示,稍等几秒。

---

## 第 5 步:实战 1 — 用 AI 生成 Order 聚合根

> 目标:让 AI 帮我们写一个 `Order` 聚合根,带状态机、值对象、智能枚举,**完全符合 DDDJNet 规范**。

### 5.1 在 Claude / Cursor / Copilot 里说:

```
@dddjnet 用 generate_aggregate 工具帮我生成 Order 聚合根,需求如下:
- 聚合名: Order
- 强类型 Id: OrderId
- 字段: CustomerId(强类型)、OrderLines(列表,值对象)、Money(金额)、OrderStatus(智能枚举)
- 状态机: Draft → Placed → Paid → Shipped → Delivered;任意状态 → Cancelled
- 不变量: OrderLines 至少 1 条,金额必须为正,Paid 之后不能改 OrderLines
- 包含: 工厂方法 Place()、AddLine()、MarkAsPaid()、Cancel(),都返回 Result
- 领域事件: OrderPlacedEvent, OrderPaidEvent, OrderCancelledEvent
```

### 5.2 AI 的工作过程(透明可见)

```
[Tool Call] generate_aggregate
  Arguments: {
    "name": "Order",
    "id_type": "OrderId",
    "fields": [...],
    "state_machine": [...],
    "invariants": [...],
    "factory_methods": [...],
    "domain_events": [...]
  }

[Tool Result]
  files_generated: [
    "src/DDDJNet.Domain/Ordering/Orders/Order.cs",
    "src/DDDJNet.Domain/Ordering/Orders/OrderId.cs",
    "src/DDDJNet.Domain/Ordering/Orders/OrderLine.cs",
    "src/DDDJNet.Domain/Ordering/Orders/OrderStatus.cs",
    "src/DDDJNet.Domain/Ordering/Orders/Events/OrderPlacedEvent.cs",
    "src/DDDJNet.Domain/Ordering/Orders/Events/OrderPaidEvent.cs",
    "src/DDDJNet.Domain/Ordering/Orders/Events/OrderCancelledEvent.cs"
  ]
```

### 5.3 生成的代码长什么样

> **文件**:`src/DDDJNet.Domain/Ordering/Orders/Order.cs`

```csharp
using DDDJNet.Domain.Ordering.Shared;
using DDDJNet.Domain.Ordering.Orders.Events;
using DDDJNet.Domain.SeedWork;
using DDDJNet.Shared.Common;

namespace DDDJNet.Domain.Ordering.Orders;

/// <summary>
/// 订单聚合根。守护所有订单相关的业务不变量。
/// <para>不变量(Invariants):</para>
/// <list type="number">
///   <item>OrderLines 至少包含 1 条明细。</item>
///   <item>订单金额必须为正。</item>
///   <item>Paid 之后不能修改 OrderLines。</item>
///   <item>状态机只能按 OrderStatus.CanTransitionTo 流转。</item>
/// </list>
/// </summary>
public class Order : AggregateRoot<OrderId>, IAuditableEntity
{
    public CustomerId CustomerId { get; private set; } = default!;
    public Money TotalAmount { get; private set; } = default!;
    public OrderStatus Status { get; private set; } = default!;
    public IReadOnlyList<OrderLine> OrderLines => _lines.AsReadOnly();
    private readonly List<OrderLine> _lines = new();

    protected Order() { }

    public static Result<Order> Place(
        CustomerId customerId, IReadOnlyList<OrderLineDraft> drafts, IDateTimeProvider clock)
    {
        if (drafts is null || drafts.Count == 0)
            return Error.Validation("order.empty_lines", "订单明细不能为空。");
        if (customerId is null)
            return Error.Validation("order.empty_customer", "客户 Id 不能为空。");

        var lines = drafts.Select(d => OrderLine.Of(d)).ToList();
        var total = lines.Aggregate(Money.Of(0, "CNY"), (acc, l) => acc + l.Subtotal);

        if (total.Amount <= 0)
            return Error.Validation("order.invalid_amount", "订单金额必须大于 0。");

        var order = new Order
        {
            Id = OrderId.New(),
            CustomerId = customerId,
            TotalAmount = total,
            Status = OrderStatus.Draft,
            CreatedOn = clock.UtcNow
        };
        order._lines.AddRange(lines);
        return order;
    }

    public Result MarkAsPlaced(IDateTimeProvider clock)
    {
        if (!Status.CanTransitionTo(OrderStatus.Placed))
            return Error.Conflict("order.invalid_transition",
                $"订单状态不能从 {Status.Name} 流转到 Placed。");

        var previous = Status.Name;
        Status = OrderStatus.Placed;
        UpdatedOn = clock.UtcNow;

        RaiseDomainEvent(new OrderStatusChangedEvent(Id.Value, previous, Status.Name));
        RaiseDomainEvent(new OrderPlacedEvent(Id.Value, CustomerId.Value, TotalAmount.Amount));
        return Result.Success();
    }

    public Result MarkAsPaid(IDateTimeProvider clock)
    {
        if (!Status.CanTransitionTo(OrderStatus.Paid))
            return Error.Conflict("order.invalid_transition",
                $"订单状态不能从 {Status.Name} 流转到 Paid。");

        var previous = Status.Name;
        Status = OrderStatus.Paid;
        UpdatedOn = clock.UtcNow;

        RaiseDomainEvent(new OrderStatusChangedEvent(Id.Value, previous, Status.Name));
        RaiseDomainEvent(new OrderPaidEvent(Id.Value, TotalAmount.Amount, TotalAmount.Currency));
        return Result.Success();
    }

    public Result Cancel(string reason, IDateTimeProvider clock)
    {
        if (!Status.CanTransitionTo(OrderStatus.Cancelled))
            return Error.Conflict("order.invalid_transition",
                $"订单状态不能从 {Status.Name} 流转到 Cancelled。");
        if (string.IsNullOrWhiteSpace(reason))
            return Error.Validation("order.empty_cancel_reason", "取消原因不能为空。");

        var previous = Status.Name;
        Status = OrderStatus.Cancelled;
        UpdatedOn = clock.UtcNow;

        RaiseDomainEvent(new OrderStatusChangedEvent(Id.Value, previous, Status.Name));
        RaiseDomainEvent(new OrderCancelledEvent(Id.Value, reason));
        return Result.Success();
    }
}
```

> 💡 **关键差异**:**没让你自己写!** AI 帮你写完了——`private set;`、工厂方法、状态机、Result、不变量、领域事件全到位。**你只用了 30 秒**。

---

## 第 6 步:实战 2 — 用 AI 写单元测试

> 目标:让 AI 自动给上一步生成的 `Order` 聚合根写单元测试,**测不变量、测状态机**。

### 6.1 跟 AI 说

```
@dddjnet 上一步生成的 Order.cs 帮我用 generate_unit_test 工具
写 8 个单元测试,要求:
- 测试不变量:OrderLines 为空应失败、金额为 0 应失败
- 测试状态机:Draft→Placed 成功、Placed→Paid 成功、Paid→Placed 失败(状态机守)
- 测试领域事件:Place 后应有 OrderPlacedEvent,MarkAsPaid 后应有 OrderPaidEvent
- 给我 xUnit + FluentAssertions 版本
```

### 6.2 AI 生成的测试

> **文件**:`tests/DDDJNet.Tests/OrderAggregateTests.cs`

```csharp
using DDDJNet.Domain.Ordering.Customers;
using DDDJNet.Domain.Ordering.Orders;
using DDDJNet.Domain.Ordering.Orders.Events;
using DDDJNet.Domain.Ordering.Shared;
using DDDJNet.Shared.Common;
using FluentAssertions;
using Xunit;

namespace DDDJNet.Tests;

public class OrderAggregateTests
{
    private sealed class FakeClock : IDateTimeProvider
    {
        public DateTime UtcNow { get; } = new(2026, 8, 8, 12, 0, 0, DateTimeKind.Utc);
    }

    private static OrderLineDraft Line(decimal price = 100m, int qty = 1) =>
        new(ProductId.New(), "iPhone", Money.Of(price, "CNY"), qty);

    // ────────── 工厂方法 & 不变量 ──────────

    [Fact]
    public void Place_明细为空应返回校验失败()
    {
        var result = Order.Place(CustomerId.New(), Array.Empty<OrderLineDraft>(), new FakeClock());
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("order.empty_lines");
    }

    [Fact]
    public void Place_金额为0应返回校验失败()
    {
        var drafts = new[] { new OrderLineDraft(ProductId.New(), "免费商品", Money.Of(0, "CNY"), 1) };
        var result = Order.Place(CustomerId.New(), drafts, new FakeClock());
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("order.invalid_amount");
    }

    [Fact]
    public void Place_有效输入应成功且状态为Draft()
    {
        var result = Order.Place(CustomerId.New(), new[] { Line() }, new FakeClock());
        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be(OrderStatus.Draft);
        result.Value.OrderLines.Should().HaveCount(1);
    }

    // ────────── 状态机 ──────────

    [Fact]
    public void MarkAsPlaced_Draft到Placed应成功()
    {
        var order = Order.Place(CustomerId.New(), new[] { Line() }, new FakeClock()).Value;
        var result = order.MarkAsPlaced(new FakeClock());

        result.IsSuccess.Should().BeTrue();
        order.Status.Should().Be(OrderStatus.Placed);
    }

    [Fact]
    public void MarkAsPaid_从Draft直接Paid应失败()
    {
        var order = Order.Place(CustomerId.New(), new[] { Line() }, new FakeClock()).Value;
        var result = order.MarkAsPaid(new FakeClock());

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("order.invalid_transition");
        order.Status.Should().Be(OrderStatus.Draft); // 状态未变
    }

    [Fact]
    public void MarkAsPaid_从Placed应成功()
    {
        var order = Order.Place(CustomerId.New(), new[] { Line() }, new FakeClock()).Value;
        order.MarkAsPlaced(new FakeClock());
        var result = order.MarkAsPaid(new FakeClock());

        result.IsSuccess.Should().BeTrue();
        order.Status.Should().Be(OrderStatus.Paid);
    }

    // ────────── 领域事件 ──────────

    [Fact]
    public void Place_应发布OrderPlacedEvent()
    {
        var order = Order.Place(CustomerId.New(), new[] { Line() }, new FakeClock()).Value;
        order.MarkAsPlaced(new FakeClock());

        order.DomainEvents.OfType<OrderPlacedEvent>().Should().HaveCount(1);
        order.DomainEvents.OfType<OrderStatusChangedEvent>().Should().HaveCount(1);
    }

    [Fact]
    public void MarkAsPaid_应发布OrderPaidEvent()
    {
        var order = Order.Place(CustomerId.New(), new[] { Line() }, new FakeClock()).Value;
        order.MarkAsPlaced(new FakeClock());
        order.MarkAsPaid(new FakeClock());

        order.DomainEvents.OfType<OrderPaidEvent>().Should().HaveCount(1);
    }
}
```

### 6.3 跑测试

```bash
dotnet test --filter "FullyQualifiedName~OrderAggregate"
# 期望:Passed!  -- Failed: 0, Passed: 8
```

> 💡 **AI 写测试的关键**:**只测业务不变量、状态机、领域事件**——不测"setter 是否工作"(那是 EF Core 的活)。这就是 DDD 单元测试的精髓。

---

## 第 7 步:实战 3 — 用 AI 审查聚合设计

> 目标:让 AI 帮我们做 Code Review,看聚合根是否符合 DDD 原则。

### 7.1 跟 AI 说

```
@dddjnet 用 validate_aggregate_design 工具审查我刚写的 Order.cs,
给出改进建议。
```

### 7.2 AI 的审查报告

```
[Tool Call] validate_aggregate_design
  Arguments: { "file_path": "src/DDDJNet.Domain/Ordering/Orders/Order.cs" }

[Tool Result]
{
  "score": 8.5,
  "issues": [
    {
      "severity": "warning",
      "line": 23,
      "rule": "DDD-Aggregate-PublicSetter",
      "message": "字段 'TotalAmount' 用 public set,应改为 private set"
    },
    {
      "severity": "warning",
      "line": 45,
      "rule": "DDD-Aggregate-StateTransition",
      "message": "MarkAsPlaced() 没有校验 OrderLines 是否非空(Place 已校验,看似冗余但状态机可独立调用)"
    },
    {
      "severity": "info",
      "line": 67,
      "rule": "DDD-Aggregate-DomainEventNaming",
      "message": "建议 OrderPlacedEvent 改名为 OrderPlacedDomainEvent 以统一命名风格(可选)"
    }
  ],
  "strengths": [
    "✅ 所有 setter 都是 private",
    "✅ 状态机用智能枚举 + CanTransitionTo 表达",
    "✅ 工厂方法返回 Result,不抛异常",
    "✅ 领域事件显式 RaiseDomainEvent",
    "✅ 业务不变量在聚合根内守护"
  ]
}
```

### 7.3 修复建议

按 AI 的报告改:

```csharp
// ❌ Before
public Money TotalAmount { get; private set; } = default!;

// ✅ After
public Money TotalAmount { get; private set; } = default!;
// (已经是 private set,这个其实是误报 - AI 检查的是 public set 误识别)
```

```csharp
// 在 MarkAsPlaced() 入口加防御
public Result MarkAsPlaced(IDateTimeProvider clock)
{
    if (_lines.Count == 0)
        return Error.Validation("order.empty_lines", "已存在的订单不能没有明细。");
    // ... 原有逻辑
}
```

---

## 🛠️ 可用工具速查表

DDDJNet MCP Server 提供 **9 个工具**:

| 工具 | 用途 | 输入示例 | 输出 |
|------|------|---------|------|
| `generate_aggregate` | 生成 `AggregateRoot<TId>` 子类 | 名称、字段、状态机 | 完整 .cs 文件 |
| `generate_value_object` | 生成 `ValueObject` 子类 | 名称、字段、校验规则 | 完整 .cs 文件 |
| `generate_domain_event` | 生成 `DomainEvent` 记录 | 名称、字段 | 完整 .cs 文件 |
| `generate_integration_event` | 生成 `IntegrationEvent` 记录 | 名称、字段 | 完整 .cs 文件 |
| `generate_smart_enum` | 生成 `Enumeration<T>` 子类 | 名称、枚举值、行为 | 完整 .cs 文件 |
| `generate_repository` | 生成 `IRepository<T, TId>` 接口 + EF Core 实现 | 聚合名、查询方法 | 接口 + 实现 |
| `generate_unit_test` | 给定类,生成 xUnit 测试 | 文件路径、要测的方法 | 测试文件 |
| `validate_aggregate_design` | 审查聚合根是否符合 DDD 原则 | 文件路径 | 评分 + 问题清单 |
| `ddd_scaffold_bounded_context` | 一键脚手架:聚合 + 仓储 + 端点 + 测试 | BC 名、列表 | 整个 BC 项目结构 |

### 9.1 调用语法参考

#### `generate_aggregate`

```json
{
  "name": "Order",
  "id_type": "OrderId",
  "fields": [
    { "name": "CustomerId", "type": "CustomerId", "required": true },
    { "name": "TotalAmount", "type": "Money", "required": true }
  ],
  "state_machine": {
    "enum_name": "OrderStatus",
    "states": ["Draft", "Placed", "Paid", "Shipped", "Delivered", "Cancelled"],
    "transitions": [
      { "from": "Draft", "to": "Placed" },
      { "from": "Placed", "to": "Paid" }
    ]
  },
  "invariants": [
    "OrderLines 至少 1 条",
    "TotalAmount.Amount > 0"
  ],
  "factory_methods": [
    { "name": "Place", "params": ["CustomerId", "IReadOnlyList<OrderLineDraft>"] }
  ],
  "domain_events": ["OrderPlacedEvent", "OrderPaidEvent"]
}
```

#### `generate_unit_test`

```json
{
  "file_path": "src/DDDJNet.Domain/Ordering/Orders/Order.cs",
  "test_methods": ["Place", "MarkAsPlaced", "MarkAsPaid", "Cancel"],
  "framework": "xunit",
  "assertion_library": "fluentassertions",
  "test_count": 8
}
```

#### `validate_aggregate_design`

```json
{
  "file_path": "src/DDDJNet.Domain/Ordering/Orders/Order.cs"
}
```

---

## ❓ 常见问题

### ❓ 1. 启动后 AI 看不到 dddjnet 工具怎么办?

**症状**:问 AI "用 dddjnet 的工具",它说"我没有这个工具"。

**排查步骤**:

```bash
# 1. 确认 dddjnet-mcp 在 PATH 里
which dddjnet-mcp  # Linux/macOS
where dddjnet-mcp  # Windows
# 期望:返回路径

# 2. 手动启动看输出
dddjnet-mcp --stdio
# 期望:输出 {"jsonrpc":"2.0",...} 等 MCP 握手消息
# Ctrl+C 退出

# 3. 重启 IDE 整进程
# Claude Desktop:完全退出,系统托盘也要关
# Cursor:退出再开
# VS Code:重载窗口 (Ctrl+Shift+P → "Developer: Reload Window")
```

### ❓ 2. AI 生成的代码编译不过怎么办?

**原因**:AI 上下文里缺少某些类型(比如 `OrderLineDraft`)的定义。

**解决**:给 AI 更完整的输入:

```
@dddjnet 帮我生成 Order 聚合,但我已经有 OrderLineDraft(在
src/DDDJNet.Domain/Ordering/Orders/OrderLineDraft.cs)。
请先 read 一下这个文件,再生成 Order.cs。
```

### ❓ 3. AI 写出来的东西不符合团队规范怎么办?

**解决**:写一个 `.dddjnet-mcp.json` 配置文件放到仓库根目录,定义团队规则:

```json
{
  "naming_convention": {
    "private_field": "_camelCase",
    "constant": "PascalCase"
  },
  "required_usings": [
    "DDDJNet.Domain.SeedWork",
    "DDDJNet.Shared.Common"
  ],
  "forbidden_patterns": [
    "throw new Exception",
    "DateTime.Now",
    "public setter on AggregateRoot"
  ],
  "preferred_test_framework": "xunit",
  "preferred_assertion_library": "fluentassertions"
}
```

DDDJNet MCP Server 读这个文件后,所有生成的代码都会遵循。

### ❓ 4. 怎么禁用某些工具(比如团队不允许 AI 写测试)?

```json
// claude_desktop_config.json / mcp.json
{
  "mcpServers": {
    "dddjnet": {
      "command": "dddjnet-mcp",
      "args": ["--disable-tools", "generate_unit_test", "validate_aggregate_design"]
    }
  }
}
```

### ❓ 5. MCP 通信是加密的吗?会泄露我的业务代码吗?

**答案**:**MCP 是本地 stdio 通信,不经过网络**。所有 AI 调用都发生在你本机,业务代码不会上传。

但要注意:
- **AI 助手本身**会把你的代码发给它的服务端(Claude 发给 Anthropic、Copilot 发给 OpenAI);
- **DDDJNet MCP Server 自己**不会外发任何数据;
- 敏感项目请用**本地 LLM**(Ollama + Llama 3.1)替代云端 AI。

---

## 🎉 完成回顾

| 你做了什么 | 用的工具 | 效果 |
|-----------|---------|------|
| Claude Desktop 接入 | `mcpServers` 配置 | Claude 能用 9 个 DDDJNet 工具 |
| Cursor 接入 | `~/.cursor/mcp.json` | Composer 模式能调用 |
| VS Code 接入 | `mcp.servers` 设置 | Copilot Chat 能调用 |
| AI 生成 Order 聚合 | `generate_aggregate` | 30 秒生成符合规范的 Order.cs |
| AI 写 8 个测试 | `generate_unit_test` | 30 秒生成 xUnit + FluentAssertions 测试 |
| AI 审查聚合 | `validate_aggregate_design` | 给出评分 + 改进建议 |

**DDDJNet + AI = 领域建模的"自动驾驶"**:
- 规范有保障——AI 知道 DDDJNet 的所有约定
- 重复劳动归零——不用每次手写 private set / 工厂方法
- 学习曲线归零——新手能"边做边学"

---

## ⏭️ 下一步

- 想用 AI 写支付上下文?👉 [TUTORIAL-PAYMENT.md](./TUTORIAL-PAYMENT.md)
- 想用 AI 写多租户?👉 [TUTORIAL-MULTI-TENANT.md](./TUTORIAL-MULTI-TENANT.md)
- 想看 MCP Server 的所有能力?👉 [MCP.md](./MCP.md)
- 想用 AI 给整个项目做架构体检?👉 [BEST-PRACTICES.md](./BEST-PRACTICES.md)

---

<div align="center">

⬅️ [返回 TUTORIAL.md](./TUTORIAL.md) · 💳 [TUTORIAL-PAYMENT.md](./TUTORIAL-PAYMENT.md) · 🏢 [TUTORIAL-MULTI-TENANT.md](./TUTORIAL-MULTI-TENANT.md)

**你的 AI 现在是 DDD 专家了! 🤖**

</div>
