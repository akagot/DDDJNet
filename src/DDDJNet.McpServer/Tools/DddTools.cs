// =============================================================================
//  DDDJNet MCP Server —— DDD 工具集合
//  -----------------------------------------------------------------------------
//  所有工具用 [McpServerTool] 标注,Claude/Cursor 调用时按 name 路由。
//  返回值都是 string(C# 代码),直接贴进项目即可编译。
// =============================================================================

using System.ComponentModel;
using ModelContextProtocol.Server;

namespace DDDJNet.McpServer.Tools;

/// <summary>
/// 一键生成 Aggregate Root 骨架。返回完整 .cs 文件内容,内含:
/// <list type="bullet">
/// <item>私有 ctor (EF Core)</item>
/// <item>公开工厂方法 (Create)</item>
/// <item>示例领域方法 + Result 模式</item>
/// <item>RaiseDomainEvent 演示</item>
/// </list>
/// </summary>
[McpServerToolType]
public sealed class AggregateTool
{
    [McpServerTool(Name = "generate_aggregate"),
     Description("生成一个 DDDJNet 风格的 AggregateRoot 骨架代码。参数:aggregateName(类名,如 Order)、rootNamespace(命名空间)、bcName(限界上下文,如 Ordering)。")]
    public string GenerateAggregate(
        [Description("聚合根类名,PascalCase,如 Order")] string aggregateName,
        [Description("根命名空间,如 MyCompany.MyApp")] string rootNamespace,
        [Description("限界上下文子命名空间,如 Ordering (将作为文件夹名)")] string bcName)
    {
        return $$"""
        using {{rootNamespace}}.Domain.SeedWork;
        using {{rootNamespace}}.Shared.Common;

        namespace {{rootNamespace}}.Domain.{{bcName}};

        /// <summary>
        /// {{aggregateName}} 聚合根 —— 业务规则的"主战场"。
        /// <para>所有变更都走领域方法,返回 <see cref="Result"/> 或 <see cref="Result{T}"/> 表达成败。</para>
        /// </summary>
        public sealed class {{aggregateName}} : AggregateRoot<{{aggregateName}}Id>
        {
            // 1) 私有构造:给 EF Core 用,业务代码禁止直接 new。
            private {{aggregateName}}() { }

            // 2) 工厂方法:用静态方法 + Result 表达"创建可能失败"的所有场景。
            public static Result<{{aggregateName}}> Create(/* TODO: 业务参数 */)
            {
                var instance = new {{aggregateName}}
                {
                    Id = {{aggregateName}}Id.New(),
                    // TODO: 字段赋值
                };

                // 3) 抛领域事件(进程内 + 集成事件走同一集合)。
                instance.RaiseDomainEvent(new {{aggregateName}}CreatedDomainEvent(
                    EventId: Guid.NewGuid(),
                    OccurredOn: DateTime.UtcNow,
                    {{aggregateName}}Id: instance.Id.Value));

                return Result<{{aggregateName}}>.Success(instance);
            }

            // 4) 业务方法示例(请按实际业务调整)。
            public Result Update(/* TODO: 业务参数 */)
            {
                // TODO: 业务校验 + 状态变更
                RaiseDomainEvent(new {{aggregateName}}UpdatedDomainEvent(
                    EventId: Guid.NewGuid(),
                    OccurredOn: DateTime.UtcNow,
                    {{aggregateName}}Id: Id.Value));
                return Result.Success();
            }
        }

        /// <summary>{{aggregateName}} 的领域事件(进程内)。</summary>
        public sealed record {{aggregateName}}CreatedDomainEvent(
            Guid EventId, DateTime OccurredOn, Guid {{aggregateName}}Id) : DomainEvent;

        public sealed record {{aggregateName}}UpdatedDomainEvent(
            Guid EventId, DateTime OccurredOn, Guid {{aggregateName}}Id) : DomainEvent;
        """;
    }
}

/// <summary>一键生成 ValueObject 骨架。</summary>
[McpServerToolType]
public sealed class ValueObjectTool
{
    [McpServerTool(Name = "generate_value_object"),
     Description("生成一个 DDDJNet 风格的 ValueObject 骨架。参数:valueObjectName(类名)、rootNamespace(命名空间)、bcName(限界上下文)。")]
    public string GenerateValueObject(
        [Description("值对象类名,PascalCase,如 Money/Address/Email")] string valueObjectName,
        [Description("根命名空间")] string rootNamespace,
        [Description("限界上下文子命名空间")] string bcName)
    {
        return $$"""
        using {{rootNamespace}}.Domain.SeedWork;

        namespace {{rootNamespace}}.Domain.{{bcName}};

        /// <summary>
        /// {{valueObjectName}} 值对象 —— 用值相等性比较,不可变。
        /// <para>典型场景:Money、Address、Email、DateRange、PhoneNumber……</para>
        /// </summary>
        public sealed class {{valueObjectName}} : ValueObject
        {
            // 1) 字段全部 readonly,只读访问。
            public /* TODO: type */ Value { get; }

            // 2) 私有构造(EF Core 需要)+ 公开工厂。
            private {{valueObjectName}}() { }

            public {{valueObjectName}}(/* TODO: ctor params */)
            {
                // TODO: 校验参数,失败抛 ArgumentException
                Value = /* TODO: assign */;
            }

            // 3) 实现 GetEqualityComponents —— 决定两个值对象何时相等。
            protected override IEnumerable<object?> GetEqualityComponents()
            {
                yield return Value;
            }

            // 4) 业务行为(领域操作)。
            public {{valueObjectName}} Add({{valueObjectName}} other) =>
                new(Value /* TODO: 真实计算 */);

            public override string ToString() => Value?.ToString() ?? string.Empty;
        }
        """;
    }
}

/// <summary>一键生成 DomainEvent 骨架。</summary>
[McpServerToolType]
public sealed class DomainEventTool
{
    [McpServerTool(Name = "generate_domain_event"),
     Description("生成 DDD 领域事件 record。参数:eventName(如 OrderPlacedEvent)、rootNamespace、bcName。")]
    public string GenerateDomainEvent(
        [Description("事件名,PascalCase,以 Event 结尾")] string eventName,
        [Description("根命名空间")] string rootNamespace,
        [Description("限界上下文子命名空间")] string bcName)
    {
        return $$"""
        using {{rootNamespace}}.Domain.SeedWork;

        namespace {{rootNamespace}}.Domain.{{bcName}}.Events;

        /// <summary>{{eventName}} 领域事件 —— 进程内通知,不跨服务。</summary>
        public sealed record {{eventName}}(
            Guid EventId,
            DateTime OccurredOn,
            // TODO: 业务字段
        ) : DomainEvent;
        """;
    }
}

/// <summary>一键生成 IntegrationEvent 骨架(用于跨服务,走 Outbox)。</summary>
[McpServerToolType]
public sealed class IntegrationEventTool
{
    [McpServerTool(Name = "generate_integration_event"),
     Description("生成 DDD 集成事件 record(走 Outbox 投递)。参数:eventName(以 IntegrationEvent 结尾)、rootNamespace、bcName。")]
    public string GenerateIntegrationEvent(
        [Description("事件名,PascalCase,以 IntegrationEvent 结尾")] string eventName,
        [Description("根命名空间")] string rootNamespace,
        [Description("限界上下文子命名空间")] string bcName)
    {
        return $$"""
        using {{rootNamespace}}.Domain.SeedWork;

        namespace {{rootNamespace}}.Domain.{{bcName}};

        /// <summary>
        /// {{eventName}} 集成事件 —— 跨限界上下文传递,先入 Outbox 再投递 MQ。
        /// <para>必填字段:</para>
        /// <list type="bullet">
        /// <item><b>EventId</b> —— 用于 Inbox 幂等去重</item>
        /// <item><b>OccurredOn</b> —— 事件发生时间(UTC)</item>
        /// </list>
        /// </summary>
        public sealed record {{eventName}}(
            Guid EventId,
            DateTime OccurredOn,
            // TODO: 跨服务需要的业务字段(尽量只放 Id + 关键状态,不要序列化整个聚合)
        ) : IntegrationEvent;
        """;
    }
}

/// <summary>一键生成 Specification 骨架。</summary>
[McpServerToolType]
public sealed class SpecificationTool
{
    [McpServerTool(Name = "generate_specification"),
     Description("生成 DDDJNet 风格的 Specification 规约类。参数:specName(以 Spec 结尾)、entityName(被约束实体)、rootNamespace。")]
    public string GenerateSpecification(
        [Description("规约类名,以 Spec 结尾,如 ActiveOrdersSpec")] string specName,
        [Description("被约束的实体名,如 Order")] string entityName,
        [Description("根命名空间")] string rootNamespace)
    {
        return $$"""
        using System.Linq.Expressions;
        using {{rootNamespace}}.Shared.Specifications;

        namespace {{rootNamespace}}.Domain.Shared.Specifications;

        /// <summary>{{specName}} —— 复用的"{{entityName}} 匹配规则"。</summary>
        public sealed class {{specName}} : Specification<{{entityName}}>
        {
            public override Expression<Func<{{entityName}}, bool>> ToExpression() =>
                x => /* TODO: 业务条件,如 x.IsActive && x.CreatedOn > DateTime.UtcNow.AddDays(-7) */ true;
        }
        """;
    }
}

/// <summary>一键生成 xUnit 单元测试骨架。</summary>
[McpServerToolType]
public sealed class UnitTestTool
{
    [McpServerTool(Name = "generate_unit_test"),
     Description("生成 xUnit 单元测试骨架(针对 Aggregate)。参数:aggregateName、rootNamespace、bcName。")]
    public string GenerateUnitTest(
        [Description("聚合根类名")] string aggregateName,
        [Description("根命名空间")] string rootNamespace,
        [Description("限界上下文子命名空间")] string bcName)
    {
        return $$"""
        using Xunit;
        using {{rootNamespace}}.Domain.{{bcName}};

        namespace {{rootNamespace}}.Tests.{{bcName}};

        /// <summary>
        /// {{aggregateName}} 聚合的单元测试。
        /// <para>建议每个领域方法写 3 个测试:Happy path + 校验失败 + 状态机非法转换。</para>
        /// </summary>
        public sealed class {{aggregateName}}Tests
        {
            [Fact]
            public void Create_Should_Return_Success_When_Input_Valid()
            {
                // Arrange
                // var args = /* TODO */;

                // Act
                var result = {{aggregateName}}.Create(/* args */);

                // Assert
                Assert.True(result.IsSuccess);
                Assert.NotNull(result.Value);
                Assert.Single(result.Value.DomainEvents); // 至少抛了一个事件
            }

            [Fact]
            public void Create_Should_Return_Failure_When_Input_Invalid()
            {
                // Arrange
                // var invalidArgs = /* TODO */;

                // Act
                var result = {{aggregateName}}.Create(/* invalidArgs */);

                // Assert
                Assert.True(result.IsFailure);
                Assert.NotNull(result.Error);
            }

            [Theory]
            [InlineData(/* TODO: 不合法的输入 */)]
            public void Update_Should_Return_Failure_When_State_Invalid(/* params */)
            {
                // Arrange
                var aggregateResult = {{aggregateName}}.Create();
                var aggregate = aggregateResult.Value;

                // Act
                var updateResult = aggregate.Update(/* TODO */);

                // Assert
                Assert.True(updateResult.IsFailure);
            }
        }
        """;
    }
}

/// <summary>用文字解释 DDD 战术模式 —— 当 AI 助手需要"先理解后写代码"时调用。</summary>
[McpServerToolType]
public sealed class ExplainPatternTool
{
    [McpServerTool(Name = "explain_ddd_pattern"),
     Description("解释 DDD 战术模式(纯文字返回)。参数:patternName(aggregate/value_object/domain_event/integration_event/specification/outbox/saga/cqrs/ubiquitous_language/bounded_context)。")]
    public string Explain(
        [Description("模式名:aggregate, value_object, domain_event, integration_event, specification, outbox, saga, cqrs, ubiquitous_language, bounded_context")] string patternName)
    {
        return patternName.ToLowerInvariant() switch
        {
            "aggregate" => """
                ## 聚合根 (Aggregate Root)

                **是什么**: 业务不变量的"守护者"。一组相关实体 + 值对象,通过唯一的 Aggregate Root 访问。

                **DDDJNet 实现**:
                - 继承 `AggregateRoot<TId>`
                - 私有 ctor + 静态 `Create()` 工厂方法
                - 业务方法返回 `Result<T>` 表达成败
                - 用 `RaiseDomainEvent(...)` 抛领域事件

                **黄金法则**:
                1. 通过根访问 —— 不允许直接 `new ChildEntity()`
                2. 不变性强约束 —— 任何业务方法都要校验后才能改状态
                3. 一个事务只改一个聚合 —— 不要跨聚合加锁
                4. 用 Id 引用其他聚合 —— 不要持有对方对象引用
                """,
            "value_object" => """
                ## 值对象 (Value Object)

                **是什么**: 用值相等性比较、没有标识、不可变的小对象。

                **典型场景**: Money, Address, Email, DateRange, PhoneNumber

                **DDDJNet 实现**:
                - 继承 `ValueObject`
                - 所有字段 `readonly` 或 `{ get; }` 无 setter
                - 实现 `GetEqualityComponents()`
                - 业务行为写成方法(如 `money.Add(other)`)

                **与实体的区别**:
                | 维度 | 值对象 | 实体 |
                |------|--------|------|
                | 相等性 | 按值 | 按 Id |
                | 可变性 | 不可变 | 可变 |
                | 标识 | 无 | 有 Id |
                """,
            "outbox" => """
                ## Outbox 模式

                **解决什么问题**: 微服务下"业务保存"与"事件发布"跨系统的双写一致性问题。

                **怎么做的**:
                1. 把要发布的事件先写进 outbox 表(与业务同事务)
                2. 后台进程轮询 outbox 表,投递到 MQ
                3. 投递成功后标记 Processed

                **DDDJNet 实现**:
                - `OutboxMessage` 实体 + `IIntegrationEvent` 接口
                - `OutboxSaveChangesInterceptor` 在 SaveChanges 前自动入箱
                - `OutboxProcessor` (HostedService) 异步投递
                - 配合 `InboxMessage` 实现消费端幂等

                **进阶特性**: Priority(0-9) / ScheduledOn(延时投递) / CorrelationId(链路追踪) / Dead Letter
                """,
            "bounded_context" => """
                ## 限界上下文 (Bounded Context)

                **是什么**: DDD 战略设计核心。一个明确的业务能力边界,内部有自己的"通用语言"。

                **DDDJNet 演示**:
                - Ordering(订单) - Order 聚合
                - Inventory(库存) - InventoryItem 聚合
                - Coupon(营销) - Coupon + CouponClaim
                - Customer(客户) - Customer 聚合

                **跨上下文通信**:
                - 同步:API 调用 / gRPC
                - 异步:集成事件 + Outbox + MQ

                **包结构**: `DDDJNet.Domain.{ContextName}/Aggregates/Events/`
                """,
            _ => $"❓ 暂不支持解释模式 '{patternName}'。已支持:aggregate, value_object, domain_event, integration_event, specification, outbox, saga, cqrs, ubiquitous_language, bounded_context",
        };
    }
}
