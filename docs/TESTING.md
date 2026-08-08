# 🧪 DDDJNet 测试策略

> 测试不是事后补的"作业",而是和代码一起生长的"活文档"。

## 测试金字塔

```
                  /\
                 /  \          E2E (Playwright / WebApplicationFactory)
                /----\         少而精,验证关键业务流程
               /      \
              /--------\       集成测试 (Testcontainers + 真实 DB)
             /          \      验证"框架 + 库"协作
            /------------\
           /              \    单元测试 (xUnit + AAA + Given-When-Then)
          /                \   海量,验证业务规则
         /------------------\
        /                    \ 架构门禁 (NetArchTest)
       /______________________\  防止架构腐化
```

DDDJNet 的目标比例:
- **单元测试** 占 ~70%(领域逻辑)
- **集成测试** 占 ~20%(数据库 / 中间件交互)
- **E2E** 占 ~5%(关键 happy path)
- **架构测试** 占 ~5%(铁律守卫)

## 1️⃣ 领域层单元测试

**目的**:验证业务规则、不变量、状态机、领域事件。

**原则**:
- 纯 in-memory,**不** mock 任何东西
- 每个测试只验证一个场景(单一职责)
- 测试名 = "业务规则名 + 场景 + 预期"

**示例**:
```csharp
public class OrderAggregateTests
{
    [Fact]
    public void Place_WhenOrderIsEmpty_ShouldReturnFailure()
    {
        // Arrange
        var order = Order.CreatePending(...);

        // Act
        var result = order.Place(...);

        // Assert
        result.IsFailure.ShouldBeTrue();
        result.Error.Code.ShouldBe("order.empty_lines");
    }

    [Fact]
    public void Place_WhenSuccessful_ShouldRaiseOrderPlacedEvent()
    {
        // Arrange
        var order = Order.CreatePending(customerId, ...);
        order.AddLine(productId, quantity: 2, unitPrice: 100m);

        // Act
        var result = order.Place(...);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        order.DomainEvents.ShouldContain(e => e is OrderPlacedEvent);
    }
}
```

## 2️⃣ 集成测试

**目的**:验证"框架 + 库 + 真实数据库"的协作。

**工具**:
- `Microsoft.AspNetCore.Mvc.Testing` 启动 in-process API
- `Testcontainers.PostgreSql` 拉起真 PostgreSQL
- `Respawn` 重置数据库(每个测试干净环境)

**示例**:
```csharp
public sealed class OrderApiTests : IClassFixture<PostgresFixture>
{
    [Fact]
    public async Task POST_Orders_WithValidData_ShouldCreateOrder()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/v1/orders", new
        {
            customerId = Guid.NewGuid(),
            currency = "CNY",
            lines = new[] { new { productId = Guid.NewGuid(), quantity = 2 } }
        });

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
    }
}
```

## 3️⃣ 架构门禁(NetArchTest)

**目的**:用自动化测试"卡死"分层依赖。

**铁律**:
| 规则 | 目的 |
|------|------|
| Domain 不依赖 EF Core / AspNetCore | 保持领域层纯净 |
| Application 不依赖 Infrastructure | 维持依赖倒置 |
| Shared 不依赖任何业务层 | 防止共享内核被污染 |
| 聚合根必须以 AggregateRoot 结尾或实现 IAggregateRoot | 强化领域模型 |
| 集成事件必须以 IntegrationEvent 结尾 | 统一事件命名 |
| 仓储接口在 Domain,实现在 Infrastructure | 维护 DDD 纪律 |

把架构测试接入 CI,**PR 阶段就能挡住 80% 的"代码逐渐乱掉"问题**。

## 4️⃣ 契约测试(Consumer-Driven)

**目的**:验证"服务 A 的输出 = 服务 B 的输入"。

**工具**:
- PactNet(.NET 生态主流)
- Spring Cloud Contract(可选)

**建议**: 跨 Bounded Context 协作(比如 Order 下单后 Inventory 预占)用 Pact 验证。

## 5️⃣ 性能/负载测试

**工具**:
- k6(JavaScript 友好)
- NBomber(.NET 友好)
- Bombardier / wrk(纯 HTTP 压测)

**建议**: 在 v1.0 GA 之前对核心 API 做基线性能测试,纳入 CI dashboard。

## 工具清单

| 工具 | 用途 | 项目 |
|------|------|------|
| xUnit v2/v3 | 测试框架 | `tests/` |
| FluentAssertions | 链式断言 | 推荐 |
| NSubstitute / Moq | Mock | 推荐 |
| Respawn | DB 重置 | `tests/IntegrationTests` |
| Testcontainers | 容器化真实依赖 | `tests/IntegrationTests` |
| NetArchTest | 架构测试 | `tests/ArchitectureTests` |
| Playwright | E2E | (未来) |
| PactNet | 契约测试 | (未来) |

## 覆盖率目标

| 层级 | 目标 |
|------|------|
| 领域层 | **≥ 90%**(业务规则必须覆盖) |
| 应用层 | **≥ 80%**(Handlers + Validators) |
| 基础设施层 | **≥ 50%**(集成测试覆盖即可) |
| API 层 | **≥ 40%**(关键端点 + 异常分支) |

## 跑测试

```bash
# 全部
dotnet test

# 指定项目 + 详细输出
dotnet test tests/DDDJNet.Tests/ --logger "console;verbosity=detailed"

# 覆盖率
dotnet test --collect:"XPlat Code Coverage"

# Watch 模式
dotnet watch test --project tests/DDDJNet.Tests/
```

## 写在最后

> "If you don't have tests, you don't have legacy code — you have untested code." —— Michael Feathers

DDDJNet 把"测试即文档"作为设计目标:每个测试都对应一条业务规则,
新人加入团队,先读测试,再看实现。
