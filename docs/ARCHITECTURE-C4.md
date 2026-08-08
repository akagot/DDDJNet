# DDDJNet C4 架构图

> 用 [C4 模型](https://c4model.com/) 从"全局到细节"四个层级描述 DDDJNet 的架构。
> 所有图均使用 Mermaid 语法,GitHub / VS Code / IntelliJ 渲染原生支持。

---

## 1️⃣ Level 1 — System Context(系统上下文)

把 DDDJNet 视为一个"系统",看它与外部用户 / 系统的关系。

```mermaid
C4Context
    title DDDJNet — System Context

    Person(user, "终端用户", "使用 DDDJNet 构建的应用的最终用户")
    Person(dev, "业务开发者", "基于 DDDJNet 编写聚合根 / 用例 / API")
    Person(ai, "AI 助手", "通过 MCP Server 协助生成 DDD 脚手架")

    System(dddjnet, "DDDJNet", ".NET 10 DDD + 微服务全栈框架")
    System_Ext(postgres, "PostgreSQL", "持久化")
    System_Ext(redis, "Redis", "HybridCache L2 / Session")
    System_Ext(rabbit, "RabbitMQ", "集成事件 / Outbox 投递目标")
    System_Ext(seq, "Seq / Grafana", "日志聚合")
    System_Ext(otel, "OpenTelemetry Collector", "链路追踪导出")

    Rel(user, dddjnet, "HTTPS 调用", "REST/JSON")
    Rel(dev, dddjnet, "使用脚手架 / 规约 / 拦截器", "NuGet")
    Rel(ai, dddjnet, "调用 MCP 工具", "stdio")
    Rel(dddjnet, postgres, "读写", "TCP/5432")
    Rel(dddjnet, redis, "缓存 / 限流", "TCP/6379")
    Rel(dddjnet, rabbit, "发收消息", "AMQP/5672")
    Rel(dddjnet, seq, "写日志", "HTTP")
    Rel(dddjnet, otel, "导出 Trace/Metrics", "OTLP/gRPC")
```

---

## 2️⃣ Level 2 — Containers(容器)

DDDJNet 一个典型应用包含哪些"可独立部署"的容器。

```mermaid
C4Container
    title DDDJNet — Container Diagram

    Person(dev, "开发者", "本地开发")
    Person(sre, "运维 / SRE", "通过 Aspire Dashboard 排障")

    System_Boundary(c1, "DDDJNet 部署单元") {
        Container(apphost, "AppHost", ".NET Aspire 13", "F5 一键编排所有资源")
        Container(api, "DDDJNet.Api", ".NET 10 Minimal API", "对外 HTTP API + 集成事件接收")
        Container(mcp, "DDDJNet.McpServer", "MCP (stdio)", "AI 工具: 生成聚合根/VO/事件/规约")
        Container(worker, "OutboxProcessor", ".NET 10 BackgroundService", "轮询 outbox → RabbitMQ")
        Container(worker2, "InboxProcessor", ".NET 10 BackgroundService", "幂等消费外部消息")
        ContainerDb(db, "PostgreSQL", "业务数据 + Outbox + Inbox + DLQ")
        ContainerDb(cache, "Redis", "HybridCache L2")
        Container(broker, "RabbitMQ", "集成事件中间件")
    }

    System_Ext(seq, "Seq", "日志聚合")
    System_Ext(otel, "OTel Collector", "链路追踪")

    Rel(dev, apphost, "dotnet run", "HTTPS")
    Rel(sre, apphost, "查看 Dashboard", "HTTP/15000")
    Rel(apphost, api, "编排", "In-process")
    Rel(apphost, mcp, "编排", "In-process")
    Rel(api, db, "读写", "EF Core/Npgsql")
    Rel(api, cache, "缓存", "StackExchange.Redis")
    Rel(api, broker, "发布 / 订阅", "MassTransit")
    Rel(worker, db, "轮询 outbox", "EF Core")
    Rel(worker, broker, "投递", "AMQP")
    Rel(worker2, broker, "订阅", "AMQP")
    Rel(worker2, db, "查 inbox / 写 DLQ", "EF Core")
    Rel(api, seq, "Serilog", "HTTP")
    Rel(api, otel, "OTLP", "gRPC")
```

---

## 3️⃣ Level 3 — Components(组件,以"分层"视角)

DDDJNet 一个进程内部的分层 / 关键组件。

```mermaid
C4Component
    title DDDJNet.Api — Component Diagram

    Container_Boundary(api, "DDDJNet.Api 进程") {
        Component(endpoints, "Endpoints", "Minimal API / Carter 模块", "暴露 HTTP 接口;按 BC 分文件")
        Component(handlers, "Application Handlers", "MediatR / 纯方法", "执行用例;返回 Result<T>")
        Component(domain, "Domain Layer", "AggregateRoot / VO / Event", "纯业务规则,无外部依赖")
        Component(repo, "Repositories", "EF Core DbContext + Spec", "读 / 写聚合")
        Component(interceptors, "EF Interceptors", "Outbox / Audit / SoftDelete / Tenant", "透明横切关注点")
        Component(outbox, "Outbox/Inbox/DLQ", "BackgroundService", "可靠消息投递 + 幂等消费")
        Component(obs, "Observability", "OpenTelemetry / Serilog", "Trace/Metric/Log 埋点")
        Component(cross, "Cross-Cutting", "HybridCache / RateLimiter / HealthCheck", "非业务基础设施")
    }

    ContainerDb(db, "PostgreSQL", "数据持久化")
    ContainerDb(cache, "Redis", "缓存")
    Container(broker, "RabbitMQ", "消息")

    Rel(endpoints, handlers, "调用", "in-process")
    Rel(handlers, domain, "操作聚合根", "in-process")
    Rel(handlers, repo, "Load/Save", "in-process")
    Rel(repo, interceptors, "SaveChanges 触发", "EF pipeline")
    Rel(interceptors, outbox, "写 outbox 表", "in-process")
    Rel(outbox, broker, "投递 / 消费", "AMQP")
    Rel(repo, db, "SQL", "TCP")
    Rel(handlers, cross, "Cache / RateLimit", "in-process")
    Rel(cross, cache, "GET/SET", "TCP")
```

---

## 4️⃣ Level 4 — Code(关键模式)

以"一个 Place Order 用例"为例,展示 DDDJNet 的核心对象协作。

```mermaid
sequenceDiagram
    autonumber
    actor Client as HTTP Client
    participant EP as OrderEndpoints<br/>(Minimal API)
    participant CMD as PlaceOrderHandler<br/>(MediatR)
    participant AR as Order<br/>(AggregateRoot)
    participant DB as ApplicationDbContext<br/>(EF Core)
    participant IC as OutboxInterceptor<br/>(SaveChangesInterceptor)
    participant DB_Table as outbox_messages<br/>(PostgreSQL)
    participant BG as OutboxProcessor<br/>(BackgroundService)
    participant MQ as RabbitMQ

    Client->>EP: POST /orders { ... }
    EP->>CMD: Send(PlaceOrderCommand)
    CMD->>AR: Order.Place(...) → Result<Order>
    AR-->>CMD: Success(order)
    AR->>AR: RaiseDomainEvent(<br/>  OrderPlacedDomainEvent +<br/>  OrderPlacedIntegrationEvent)
    Note over AR: 领域事件 + 集成事件<br/>都进 DomainEvents 集合
    CMD->>DB: Add(order)
    CMD->>DB: SaveChangesAsync()
    DB->>IC: SavingChangesAsync()
    IC->>DB_Table: INSERT outbox_messages<br/>(扫 DomainEvents.OfType<IIntegrationEvent>())
    IC-->>DB: 业务 + outbox 同事务写入
    DB-->>CMD: 1 row affected
    CMD-->>EP: Result.Success(order)
    EP-->>Client: 201 Created + Location

    loop 每 1s 轮询
        BG->>DB: SELECT * FROM outbox_messages<br/>WHERE ProcessedOn IS NULL
        BG->>MQ: publish( OrderPlacedIntegrationEvent )
        MQ-->>BG: ack
        BG->>DB: UPDATE outbox_messages SET ProcessedOn = now()
    end
```

---

## 📐 模块视图(DDD Bounded Contexts)

```mermaid
graph TB
    subgraph SharedKernel["Shared Kernel"]
        Guard["Guard / Result / Maybe / Spec / UuidV7"]
    end

    subgraph Ordering["Ordering BC"]
        OrderAR[Order Aggregate]
        OrderEvents[Domain Events]
        OrderCommands[Commands]
        OrderQueries[Queries]
    end

    subgraph Inventory["Inventory BC"]
        ItemAR[InventoryItem Aggregate]
        ItemEvents[Domain Events]
    end

    subgraph Coupons["Coupons BC"]
        CouponAR[Coupon Aggregate]
    end

    subgraph SharedInfra["Shared Infrastructure"]
        Outbox[(Outbox / Inbox / DLQ)]
        Auditing[Audit / SoftDelete / MultiTenant]
    end

    OrderAR -.->|publish| OrderEvents
    OrderEvents -.->|via Outbox| Outbox
    Outbox -.->|consume| ItemEvents
    ItemEvents -.->|update| ItemAR

    CouponAR -.->|apply| OrderCommands
    OrderCommands --> OrderAR

    OrderAR --- Auditing
    ItemAR --- Auditing
    CouponAR --- Auditing
```

---

## 🔄 部署视图(Production)

```mermaid
graph LR
    subgraph K8s["Kubernetes Cluster"]
        Ingress[Ingress / API Gateway<br/>YARP / Nginx]
        API1[Api Pod 1]
        API2[Api Pod 2]
        API3[Api Pod 3]
        Worker1[Outbox/Inbox Worker 1]
        Worker2[Outbox/Inbox Worker 2]

        subgraph Data["StatefulSet"]
            PG[(PostgreSQL<br/>+ PgBouncer)]
            Redis[(Redis Cluster)]
            Rabbit[(RabbitMQ<br/>Quorum Queue)]
        end
    end

    OTel[OTel Collector]
    Prom[Prometheus]
    Graf[Grafana]
    Seq[Seq / Loki]

    Ingress --> API1
    Ingress --> API2
    Ingress --> API3
    API1 --> PG
    API2 --> PG
    API3 --> PG
    API1 --> Redis
    API2 --> Redis
    API3 --> Redis
    API1 --> Rabbit
    API2 --> Rabbit
    API3 --> Rabbit
    Worker1 --> PG
    Worker1 --> Rabbit
    Worker2 --> PG
    Worker2 --> Rabbit

    API1 -.->|OTLP| OTel
    Worker1 -.->|OTLP| OTel
    OTel --> Prom
    OTel --> Seq
    Prom --> Graf
```

---

## 📎 参考

- [C4 Model 官方网站](https://c4model.com/)
- [Structurizr DSL(可生成 C4 图的另一种格式)](https://structurizr.com/)
- [Mermaid 官方文档](https://mermaid.js.org/)
