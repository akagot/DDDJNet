# ECommerce.OrderService — DDDJNet 官方示例

> 一个"开箱即跑"的小型电商订单服务,完整展示 DDDJNet 的核心能力。

## 🎯 演示能力清单

| 能力 | 演示位置 |
| --- | --- |
| **聚合根 + 强类型 ID** | `Order` / `OrderId` |
| **值对象** | `Money` / `Address` |
| **领域事件** | `OrderPlacedDomainEvent` / `OrderCancelledDomainEvent` |
| **集成事件 + Outbox** | `OrderPlacedIntegrationEvent` + `OutboxSaveChangesInterceptor` |
| **Result 模式** | `Order.Place(...)` 返回 `Result<Order>` |
| **Guard 条款** | `Guard.AgainstNull/AgainstNegative/...` |
| **Maybe 模式** | `Maybe<Order>` 包装"找不到"的查询结果 |
| **规约 (Specification)** | `OverdueOrderSpec` / `HighValueOrderSpec` |
| **乐观并发** | `Order.Version` (xmin / RowVersion) |
| **软删除** | `Order.IsDeleted` |
| **审计** | `Order.CreatedOn` / `Order.UpdatedOn` 自动填充 |
| **多租户** | `Order.TenantId` 全局查询过滤 |
| **Outbox + Inbox + DLQ** | `OutboxProcessor` / `InboxProcessor` / `OutboxDeadLetterProcessor` |
| **API 层( Minimal API + Carter)** | `Api/Endpoints/OrderEndpoints.cs` |
| **HybridCache** | `GetOrderByIdQuery` 走 L1+L2 |
| **Rate Limiting** | `POST /orders` 受限流保护 |
| **MCP 工具** | MCP Server 提供 `generate_aggregate` 等 7 个 DDD 工具 |
| **Aspire 编排** | `AppHost` 一键拉起 PG + Redis + RabbitMQ + Seq |
| **架构测试** | `NetArchTest` 强制依赖方向 |
| **单元测试** | `tests/` 下覆盖核心聚合根行为 |

## 🚀 快速启动

```bash
# 1. 启动基础设施(Aspire AppHost)
dotnet run --project src/ECommerce.OrderService.AppHost

# 2. Aspire Dashboard 会在 http://localhost:15000 自动打开
#    看到 Postgres / Redis / RabbitMQ / Seq / OrderService.Api 全部 Healthy 后:

# 3. 调用 API
curl -X POST http://localhost:5000/orders \
  -H "Content-Type: application/json" \
  -H "X-Tenant-Id: acme" \
  -d '{
    "customerId": "cust-001",
    "shippingAddress": { "country": "CN", "city": "Shanghai", "street": "Nanjing Rd 100" },
    "lines": [
      { "productId": "sku-001", "quantity": 2, "unitPrice": 99.00 }
    ]
  }'
```

## 📂 目录结构

```
samples/ECommerce.OrderService/
├── src/
│   ├── ECommerce.OrderService.Domain/         # 聚合根 / 事件 / 规约
│   │   └── Orders/
│   │       ├── Order.cs                       # 聚合根
│   │       ├── OrderId.cs                     # 强类型 Id (UUID v7)
│   │       ├── OrderLine.cs                   # 实体
│   │       ├── Money.cs                       # 值对象
│   │       ├── Address.cs                     # 值对象
│   │       ├── Events/                        # 领域事件
│   │       └── Specifications/                # 规约
│   ├── ECommerce.OrderService.Application/    # 用例 / CQRS
│   │   └── Orders/
│   │       ├── Commands/                      # 写命令
│   │       └── Queries/                       # 读查询
│   ├── ECommerce.OrderService.Infrastructure/ # EF Core / Outbox / 拦截器
│   ├── ECommerce.OrderService.Api/            # Minimal API / Carter
│   └── ECommerce.OrderService.AppHost/        # .NET Aspire 编排
└── tests/
    ├── ECommerce.OrderService.UnitTests/      # xUnit + NSubstitute
    └── ECommerce.OrderService.ArchitectureTests/  # NetArchTest
```

## 🧪 测试

```bash
dotnet test
```

> 集成测试会通过 Testcontainers 自动拉起 PostgreSQL 真实容器,
> 首次运行需要 Docker 已启动。

## 📚 学习路径

1. 先读 `Order.cs` —— 看 DDDJNet 的聚合根写法。
2. 再看 `OrderEndpoints.cs` —— 看 API 层如何把领域对象暴露为 HTTP。
3. 最后看 `ApplicationDbContext.cs` —— 看 EF Core 拦截器如何与领域事件协作。
