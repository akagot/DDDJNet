# 📊 DDD 与 .NET 微服务框架最佳实践深度研究(2026)

> **研究日期**:2026-08-08  
> **目标读者**:DDDJNet 架构组  
> **结论**:基于 10 个代表框架的横向对比,提炼 DDDJNet 2026+ 升级路线图。

---

## 📑 目录

- [研究背景与目标](#研究背景与目标)
- [10 个代表框架横向对比](#10-个代表框架横向对比)
- [框架 1: ABP Framework](#框架-1-abp-framework)
- [框架 2: eShopOnContainers](#框架-2-eshoponcontainers)
- [框架 3: eShop(.NET Aspire)](#框架-3-eshopnet-aspire)
- [框架 4: Ardalis CleanArchitecture](#框架-4-ardalis-cleanarchitecture)
- [框架 5: jbogard ContosoUniversity](#框架-5-jbogard-contosouniversity)
- [框架 6: Vogen](#框架-6-vogen)
- [框架 7: Wolverine](#框架-7-wolverine)
- [框架 8: Carter](#框架-8-carter)
- [框架 9: MassTransit](#框架-9-masstransit)
- [框架 10: NetArchTest](#框架-10-netarchtest)
- [DDDJNet 2026 升级路线图](#dddjnet-2026-升级路线图)
- [风险与缓解](#风险与缓解)
- [总结](#总结)

---

## 研究背景与目标

DDDJNet 在 2025 年完成了 v1.0.0 发布,基于 .NET 10 + C# 14 + Aspire 13 + DDD 战术模式。但在以下问题上仍需回答:

1. **对标谁?** — 主流 .NET DDD / 微服务框架各自的"杀手锏"是什么?
2. **抄什么?** — 我们能借鉴哪些具体模式?
3. **避什么?** — 哪些"看起来很美但实际有坑"的设计?
4. **下一步?** — 2026 H2 - 2027 H1,DDDJNet 应该演进到什么形态?

为此我们研究了 10 个代表项目。

---

## 10 个代表框架横向对比

| 框架 | 类别 | Star 数 | 维护活跃度 | 商业化 | 杀手锏 |
|------|------|---------|-----------|--------|--------|
| **ABP Framework** | 全家桶 DDD 框架 | 13k+ | 极高 | 有商业版 | 模块化、Suite 工具 |
| **eShopOnContainers** | 微服务参考 | 24k+ | 已归档 | 微软官方 | CQRS+DDD 完整示例 |
| **eShop (新)** | Aspire 微服务 | 9.6k+ | 活跃 | 微软官方 | Aspire 编排 |
| **Ardalis CleanArch** | Clean Arch 模板 | 16k+ | 活跃 | 个人+商业课 | Specification / Result |
| **jbogard Contoso** | VSA 范本 | 4k+ | 活跃 | 微软 MVP | Vertical Slice |
| **Vogen** | 源生成器 | 2.6k+ | 活跃 | MIT | 强类型 ID |
| **Wolverine** | 消息总线 | 1.5k+ | 活跃 | MIT | 编译期生成 |
| **Carter** | Minimal API 模块 | 2.5k+ | 低频 | MIT | 轻量端点组织 |
| **MassTransit** | 分布式应用框架 | 7k+ | 活跃 | v9 商业化 | 多传输、Saga |
| **NetArchTest** | 架构测试 | 1.6k+ | 活跃 | MIT | 编译期红线 |

---

## 框架 1: ABP Framework

**仓库**: https://github.com/abpframework/abp  
**官网**: https://abp.io

### 核心问题
在企业级 .NET 应用中,DDD 模块化、权限/多租户/审计/本地化/后台作业等"横切关注点"被无数项目用"重复造轮子"的方式各自实现,且没有统一约定。ABP 提供"全家桶"式框架,把这些基础设施一次性沉淀下来。

### 杀手锏特性
- **完整 DDD 基类**:`Entity<TKey>` / `AggregateRoot<TKey>` / `ValueObject` / `IRepository<T,TKey>` 自动审计、软删除、并发控制
- **模块系统**:`[DependsOn(...)]` 显式声明模块依赖
- **多租户**:支持库级、Schema 级、共享库 + 列过滤三种隔离策略
- **ABP Suite / ABP Studio**:可视化代码生成工具
- **预置业务模块**:Identity、Permission、Feature、Setting、Blob Storing、Background Jobs

### 2026 最新版本特性(v9.1 - v10.0)
- v9.0 全面支持 .NET 9、OpenIddict 6、Blazor WebApp 统一模型
- v9.3 升级 RabbitMQ.Client 至 7.x(全异步),MySQL 切换为官方 Provider
- v10.0 RC 阶段,全面对齐 Aspire 与 .NET 10
- ABP Studio:可视化微服务编排与模块依赖图

### 与 DDDJNet 对比
ABP 是"重"框架,学习曲线陡、模板侵入性强、运行时反射多。DDDJNet 走相反路:**只提供 30% 必要基础设施,剩下 70% 让代码直接可见**。

### 可借鉴模式

**模块依赖 + 约定注册**(`DependsOn` 模式)
```csharp
[DependsOn(
    typeof(AbpDomainModule),
    typeof(AbpMongoDbModule),
    typeof(MyProjectDomainModule))]
public class MyProjectApplicationModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddMongoDbContext<MyProjectDbContext>(opts => { });
    }
}
```

**带领域事件的聚合根基类**
```csharp
public abstract class AggregateRoot<TKey> : Entity<TKey>
{
    private readonly List<IDomainEvent> _events = new();
    public IReadOnlyList<IDomainEvent> DomainEvents => _events;

    protected void AddDomainEvent(IDomainEvent e) => _events.Add(e);
    public void ClearDomainEvents() => _events.Clear();
}
```

---

## 框架 2: eShopOnContainers

**仓库**: https://github.com/dotnet-architecture/eShopOnContainers

### 核心问题
为 .NET 团队提供"教科书级"的微服务参考实现,演示 CQRS + DDD + 事件总线 + API 网关 + 容器编排的全套打法。

### 杀手锏特性
- **多 Bounded Context**:Catalog、Basket、Ordering、Payment、Identity、Marketing、Locations
- **CQRS 简化版**:Order 微服务使用命令/查询分离,查询用 Dapper 直连
- **集成事件总线**:基于 RabbitMQ + 轻量 EventBus 抽象
- **API Gateway + BFF**:Ocelot 实现 Web/Mobile 双网关
- **Polly 弹性**:熔断/重试/超时全套样板

### 2026 最新版本特性
官方仓库已于 2023 年归档,被新 eShop(基于 Aspire)取代,但仍是 DDD + 微服务**学习教材**的事实标准。

### 与 DDDJNet 对比
eShopOnContainers 是"教学工程",代码量大、风格混搭,不是"框架"。DDDJNet 应将其作为"模式目录"——挑选适合自身规模的片段。

### 可借鉴模式

**集成事件总线抽象 + Outbox 模式骨架**
```csharp
public interface IIntegrationEventService
{
    Task PublishThroughEventBusAsync(IntegrationEvent evt);
    Task SaveEventAndCatalogContextChangesAsync(CatalogDbContext ctx);
}
```

**聚合根 + 领域事件 → 集成事件 显式翻译器**
```csharp
public class OrderStartedDomainEventHandler 
    : INotificationHandler<OrderStartedDomainEvent>
{
    public Task Handle(OrderStartedDomainEvent n, CancellationToken ct)
    {
        var integrationEvent = new OrderStartedIntegrationEvent(
            n.Order.Id, n.Order.OrderStatus, n.Order.BuyerId);
        return _integrationEventService.AddAndSaveEventAsync(integrationEvent);
    }
}
```

---

## 框架 3: eShop(.NET Aspire)

**仓库**: https://github.com/dotnet/eShop

### 核心问题
当云原生 + Aspire 编排成为 .NET 主线后,eShopOnContainers 那种"docker-compose 大杂烩"已过时。新版 eShop 演示如何在 Aspire AppHost 中**声明式**编排微服务。

### 杀手锏特性
- **Aspire AppHost 单点编排**:所有服务、PG、Redis、RabbitMQ 都通过 `AddProject` / `AddPostgres` / `AddRedis` 声明
- **服务发现 + OpenTelemetry 默认开启**
- **.NET 9 + Duende IdentityServer 7.1 + Blazor WebApp + MAUI** 三端统一
- **AI 集成**:使用 `IEmbeddingGenerator` 实现向量搜索
- 事件总线部分已迁移到 **Wolverine 6/7**

### 2026 最新版本特性
- 集成 `Microsoft.Extensions.AI` 实现 RAG
- AOT-friendly 容器镜像
- 仪表盘内置 GenAI 工具调用追踪
- Aspire 9.5 引入按环境的镜像标签注入

### 与 DDDJNet 对比
新 eShop 把"DDD/CQRS/事件总线"降级为局部决策,把"Aspire 编排/可观测性"作为一等公民。DDDJNet 应参考其"**领域清晰 + 平台简化**"的双轨策略。

### 可借鉴模式

**AppHost 声明式服务编排**
```csharp
var builder = DistributedApplication.CreateBuilder(args);
var catalogDb = builder.AddPostgres("pg").AddDatabase("catalogdb");
var cache = builder.AddRedis("cache");
var rabbit = builder.AddRabbitMQ("messaging");
var catalog = builder.AddProject<Projects.Catalog_API>("catalog")
    .WithReference(catalogDb).WithReference(cache).WithReference(rabbit)
    .WaitFor(catalogDb);
builder.AddProject<Projects.WebApp>("webapp")
    .WithExternalHttpEndpoints().WithReference(catalog);
```

---

## 框架 4: Ardalis CleanArchitecture

**仓库**: https://github.com/ardalis/CleanArchitecture  
**官网**: https://www.ardalis.com

### 核心问题
在 .NET 生态缺少"权威"的 Clean Architecture 模板时,开发者各自实现分层、注册、规约模式。Ardalis 模板提供"事实标准"的脚手架与配套类库(`Ardalis.Specification`、`Ardalis.Result`、`Ardalis.SmartEnum`、`Ardalis.GuardClauses`、`Ardalis.StronglyTypedId`)。

### 杀手锏特性
- 严格四层:`Domain → Application → Infrastructure → Web`
- `IRepositoryBase<T>` + `Specification<T>` 模式消除自定义仓储爆炸
- `Result<T>` 模式代替抛异常
- `GuardClauses` 简化防御性检查
- **.NET 10 + Aspire 默认开启**(v11.0)

### 2026 最新版本特性(v11.0)
- 全量升级 .NET 10、Aspire 11
- 默认 Aspire 编排 + 编译时 Mediator
- Vogen 用于 Title/Description 等 Value Object
- 弃用 MediatR 反射版本以追求 AOT 兼容

### 与 DDDJNet 对比
Ardalis 是"模板 + 类库组合",DDDJNet 可直接复用其 `Specification` 模式与分层结构。

### 可借鉴模式

**Specification 模式 + 仓储抽象**
```csharp
public class CustomerByIdSpec : Specification<Customer>, ISingleResultSpecification
{
    public CustomerByIdSpec(int id) => Query.Where(c => c.Id == id).Include(c => c.Addresses);
}

public class CustomerService
{
    private readonly IRepositoryBase<Customer> _repo;
    public Task<Customer?> GetAsync(int id, CancellationToken ct) =>
        _repo.FirstOrDefaultAsync(new CustomerByIdSpec(id), ct);
}
```

**Result 模式 + 显式错误传递**
```csharp
public sealed class CreateCustomerHandler : IRequestHandler<CreateCustomerCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateCustomerCommand req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.Name))
            return Result<int>.Invalid(new ValidationError("Name", "Required"));
        var id = await _repo.AddAsync(new Customer(req.Name), ct);
        return Result<int>.Success(id);
    }
}
```

---

## 框架 5: jbogard ContosoUniversity

**仓库**: https://github.com/jbogard/ContosoUniversityDotNetCore-Pages

### 核心问题
当项目规模到几十个 feature 时,"Controller/Service/Repository/Model"四层切分让代码散落 4-5 个目录。Jimmy Bogard 的样本给出"按特性垂直切片"的工程化范式。

### 杀手锏特性
- **Vertical Slice Architecture**:每个 feature 一个文件夹
- **CQRS + MediatR**:`IRequest` / `IRequestHandler` 显式切分
- **AutoMapper + FluentValidation** 配套
- 集成 .NET 10、Aspire 11、Testcontainers

### 2026 最新版本特性
- 升级 .NET 10、SQLite/PostgreSQL 切换到 Testcontainers
- 新增 Aspire AppHost
- 切换到 pwsh + DiS 构建脚本

### 与 DDDJNet 对比
Contoso 是"教科书级 sample",展示"如何把 DDD 落到一个 Razor Pages 项目",**没有提供框架**。

### 可借鉴模式

**单文件 Slice(Handler + Validator + Mapping 内聚)**
```csharp
public static class CreateCourse
{
    public record Command(string Title, int Credits) : IRequest<int>;

    public class Validator : AbstractValidator<Command>
    {
        public Validator() => RuleFor(c => c.Title).NotEmpty().MaximumLength(100);
    }

    public class Handler : IRequestHandler<Command, int>
    {
        private readonly SchoolContext _db;
        public Handler(SchoolContext db) => _db = db;
        public async Task<int> Handle(Command req, CancellationToken ct)
        {
            var course = new Course { Title = req.Title, Credits = req.Credits };
            _db.Courses.Add(course);
            await _db.SaveChangesAsync(ct);
            return course.Id;
        }
    }
}
```

---

## 框架 6: Vogen

**仓库**: https://github.com/SteveDunn/Vogen

### 核心问题
C# 长期存在"primitive obsession"——`int customerId`、`Guid productId` 在签名上完全可互换。Vogen 用源生成器在编译期注入"基于原始类型的强类型包装",性能接近裸类型。

### 杀手锏特性
- `[ValueObject<int>]` 一行定义,**自动生成** `From` / `Equals` / `GetHashCode` / `==` / `!=` / 序列化
- **Roslyn 分析器强制构造规则**:禁止 `new T()`、`default(T)`、反射构造
- 内置 EF Core、System.Text.Json、Dapper、Swashbuckle 集成
- 支持 `Validation` 与 `Normalization` 静态方法钩子
- **接近裸类型的性能**(零分配 `readonly struct`)

### 2026 最新版本特性
- 完整 .NET 10 支持 + 全新的 `VogenDefaults` 全局配置
- 完整的 `AspNetCore.OpenApi` schema transformer
- 与 MassTransit / Wolverine / MediatR 集成文档完善

### 可借鉴模式

**强类型 ID + 工厂方法 + 验证**
```csharp
[ValueObject<int>(conversions: Conversions.EfCoreValueConverter)]
public readonly partial struct CustomerId
{
    private static Validation Validate(int value) =>
        value > 0 ? Validation.Ok : Validation.Invalid("must be > 0");

    public static CustomerId New() => From(IdGenerator.NewInt());
}
```

---

## 框架 7: Wolverine

**仓库**: https://github.com/jasperfx/wolverine

### 核心问题
传统消息总线(MediatR、MassTransit)启动慢、热路径反射调用多。Wolverine 用**编译时代码生成** + **持久化 inbox/outbox** 解决。

### 杀手锏特性
- **零反射消息路由**:编译期生成 Handler 调用代码
- **Transaction Inbox/Outbox** 原生支持 PostgreSQL/SQL Server/SQLite/MySQL/Oracle
- **Saga 持久化**:Lightweight / Marten / EF Core 三种存储
- **HTTP Endpoint → Handler 编译生成**
- **多租户 Conjoined Tenancy**(v6.21+)
- **Claim-check 大消息 offload**:NATS JetStream / PostgreSQL LOB / GCS / S3

### 2026 最新版本特性
- v6.21 引入 EF Core Conjoined Multi-Tenancy
- v6.22 Claim-check 全家桶
- 与 Marten 9.18 / JasperFx 2.34 对齐
- 自动化健康检查 / 监听节点 inbox 恢复

### 与 DDDJNet 对比
Wolverine 是"**唯一开源、仍活跃**、完全 MIT、**不商业化**"的消息框架(对比 MassTransit v9 已商业化);自包含 in-process mediator + durable messaging。

### 可借鉴模式

**强类型 Handler + 编译期路由**
```csharp
public record CreateOrder(Guid CustomerId, decimal Amount);
public record OrderCreated(Guid OrderId);

public static class CreateOrderHandler
{
    public static async Task<OrderCreated> Handle(
        CreateOrder cmd, IDocumentSession session, CancellationToken ct)
    {
        var order = new Order(cmd.CustomerId, cmd.Amount);
        session.Store(order);
        await session.SaveChangesAsync(ct);
        return new OrderCreated(order.Id);
    }
}

builder.Host.UseWolverine(opts =>
{
    opts.PersistMessagesWithPostgresql(connectionString);
    opts.ListenForMessagesFromPostgresql();
});
```

**Saga 静态定义(事件驱动状态机)**
```csharp
public class OrderSaga : Saga
{
    public Guid OrderId { get; set; }
    public List<OrderAction> Actions { get; set; } = new();

    public static (OrderSaga, OrderTimeout) Start(StartOrder msg) =>
        (new OrderSaga { OrderId = msg.OrderId },
         new OrderTimeout(msg.OrderId, TimeSpan.FromMinutes(30)));

    public void Handle(ApproveAction cmd, CommandBus bus) { /* ... */ }
    public void Handle(OrderTimeout timeout) { /* ... */ }
}
```

---

## 框架 8: Carter

**仓库**: https://github.com/CarterCommunity/Carter

### 核心问题
ASP.NET Core Minimal API 在小项目优雅,但端点超 20-30 个时,`Program.cs` 变成"500 行的注册清单"。Carter 提供 `ICarterModule` 契约把端点**按 feature 自动发现**。

### 杀手锏特性
- `ICarterModule.AddRoutes(IEndpointRouteBuilder)` 契约,DI 自动发现
- `MapCarter()` 一行注册所有模块
- 内置 `BindFile`、内容协商、FluentValidation 集成(`context.Validate<T>()`)
- 100% 兼容 Minimal API
- 极轻量、零反射

### 可借鉴模式

**ICarterModule + 静态 Handler 风格**
```csharp
public class OrdersModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var grp = app.MapGroup("/api/orders").RequireAuthorization();
        grp.MapGet("/{id:guid}", GetById).WithName("GetOrder");
        grp.MapPost("/", Create).WithName("CreateOrder");
    }

    private static async Task<IResult> GetById(
        Guid id, IOrderService svc, CancellationToken ct)
    {
        var order = await svc.GetAsync(id, ct);
        return order is null ? Results.NotFound() : Results.Ok(order);
    }
}
```

---

## 框架 9: MassTransit

**仓库**: https://github.com/MassTransit/MassTransit

### 核心问题
在 .NET 生态缺少"开箱即用、强类型、跨传输"的消息总线。MassTransit 提供"一次编写,到处运行"(RabbitMQ、Azure Service Bus、ActiveMQ、SQS、Kafka、gRPC、SQL)的抽象。

### 杀手锏特性
- 多种 Transport:RabbitMQ / Azure Service Bus / SQS / ActiveMQ / Kafka / gRPC / **SQL**
- 强类型 Consumer、Saga
- Job Consumers(v8.3+ 支持长时间任务状态保存)
- 内置 In-Memory / Transactional Outbox
- **TestHarness** 测试框架

### 2026 最新版本特性(重大变化)
- **v8 仍 Apache 2.0**,社区维护到 2026 年底
- **v9 已于 2025-04 转为商业授权**(中小企业约 $4,000/年、大企业约 $12,000/年)
- v8.5+ 持续安全补丁
- OpenTelemetry 改进 + SQL 传输性能优化

### 与 DDDJNet 对比
商业化转型后,DDDJNet 应警惕"长期锁定风险"。**主用 Wolverine(MIT 永久)**,仅在需要 SQS / Azure Service Bus 等 Wolverine 尚未覆盖的传输时**仍使用 MassTransit v8**。

### 可借鉴模式

**强类型 Consumer + 自动重试 / 死信**
```csharp
public class OrderPlacedConsumer : IConsumer<OrderPlaced>
{
    private readonly IInventoryService _inventory;
    public OrderPlacedConsumer(IInventoryService inv) => _inventory = inv;
    public Task Consume(ConsumeContext<OrderPlaced> ctx) =>
        _inventory.ReserveAsync(ctx.Message.OrderId, ctx.CancellationToken);
}

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<OrderPlacedConsumer>(cfg => cfg.UseMessageRetry(r => r.Immediate(3)));
    x.UsingRabbitMq((ctx, cfg) => cfg.ReceiveEndpoint("inventory", e =>
    {
        e.ConfigureConsumer<OrderPlacedConsumer>(ctx);
    }));
});
```

---

## 框架 10: NetArchTest

**仓库**: https://github.com/BenMorris/NetArchTest

### 核心问题
架构图"画在 PPT 上就过时",团队每天都在"踩破边界"。NetArchTest 把架构规则变成**可执行的测试**。

### 杀手锏特性
- 流畅 API:`Types.InAssembly(...).That().ResideInNamespace(...).ShouldNot().HaveDependencyOn(...)`
- 基于 Mono.Cecil 反射分析程序集
- 可与 xUnit / NUnit / MSTest 集成;CI 中跑失败时阻断 merge
- 派生项目 NetArchTest.eNhancedEdition 增强 predicate

### 可借鉴模式

**分层依赖规则**
```csharp
[Fact]
public void Domain_Should_Not_Depend_On_Infrastructure()
{
    var result = Types.InAssembly(typeof(Order).Assembly)
        .That().ResideInNamespace("DDDJNet.Domain")
        .ShouldNot().HaveDependencyOn("DDDJNet.Infrastructure")
        .GetResult();
    Assert.True(result.IsSuccessful, result.GetUserMessage());
}

[Fact]
public void Domain_Should_Not_Depend_On_EFCore()
{
    var result = Types.InAssembly(typeof(Order).Assembly)
        .That().ResideInNamespace("DDDJNet.Domain")
        .ShouldNot().HaveDependencyOn("Microsoft.EntityFrameworkCore")
        .GetResult();
    Assert.True(result.IsSuccessful);
}
```

**模块间引用白名单(仅 Contracts)**
```csharp
[Fact]
public void Modules_Should_Not_Reference_Other_Modules_Runtime()
{
    var allowed = new[] { "MyProject.Modules.Contracts", "MyProject.BuildingBlocks" };
    var modulesDir = Path.Combine(GetSolutionRoot(), "src", "Modules");
    foreach (var csproj in Directory.GetFiles(modulesDir, "*.csproj", SearchOption.AllDirectories))
    {
        var refs = XDocument.Load(csproj).Descendants("ProjectReference")
            .Select(x => x.Attribute("Include")!.Value);
        var illegal = refs.Where(r => r.Contains("Modules.") && !allowed.Any(a => r.Contains(a)));
        Assert.Empty(illegal);
    }
}
```

---

## DDDJNet 2026 升级路线图

> 采用**三阶段**渐进式升级,每阶段目标明确、依赖清晰、可独立交付。

### 阶段 1(2026 Q3 - Q4):打基础 · 编译期类型与架构红线

| 主题 | 行动 | 收益 |
|---|---|---|
| **强类型 ID 全量切换** | 引入 Vogen 生成所有 `*Id` / `*Amount` / `*Status`,禁用裸 `int`/`Guid` | 编译期阻止 ID 错配;性能零损失 |
| **架构合规性测试** | 引入 NetArchTest + NeVeSpl Enhanced;建立 14 条硬规则 | 防止架构腐烂;CI 红线 |
| **Result 模式落地** | 引入 `Ardalis.Result`,所有 Application Service 改用 `Task<Result<T>>` | 错误显式传递 |
| **Specification 模式试点** | 在 Order BC 试点 `Specification<T>` | 可复用查询对象,减少仓储爆炸 |
| **Carter 取代 Controller 模板** | 新模块一律用 `ICarterModule`,老模块渐进迁移 | Program.cs 永久保持"简短" |

**交付物**:架构合规测试 100% 通过,强类型 ID 在 1 个 BC 全量使用。

### 阶段 2(2027 H1):消息与编排 · Wolverine + Aspire

| 主题 | 行动 | 收益 |
|---|---|---|
| **Wolverine 取代 MediatR + 队列** | 全量迁移到 Wolverine(in-process + 持久化 inbox/outbox) | 冷启动快;AOT 友好;不再"双框架" |
| **Saga 化业务流程** | 把"订单-库存-支付"等长流程建模为 Wolverine Saga | 状态可观测、可恢复 |
| **.NET Aspire 化** | 引入 Aspire AppHost,统一编排服务、Postgres、Redis、RabbitMQ | 平台级可观测性 + 服务发现 |
| **OpenAPI & 契约测试** | Vogen + .NET 10 OpenAPI Transformer 自动生成准确 Schema | 文档与代码同步 |
| **CQRS 拆读库(可选)** | 在 Order/Reporting 场景试点 Dapper 读库 | 查询性能 + 隔离 |

**交付物**:Wolverine 落地 + Aspire 编排 + 至少 1 个 Saga 业务流程。

### 阶段 3(2027 H2 - 2028 H1):平台化 · AI + 多租户 + 商业友好

| 主题 | 行动 | 收益 |
|---|---|---|
| **Conjoined Multi-Tenancy** | 启用 Wolverine 6.21+ 的 EF Core Conjoined Tenancy | 一行配置,租户隔离零侵入 |
| **GenAI 集成骨架** | 引入 `Microsoft.Extensions.AI`,在 Catalog/Support 等场景试点 Embedding + RAG | 与主流 eShop 对齐 |
| **商业锁定规避** | 全面验证"无 MassTransit v9 依赖",仅保留 v8 应急方案 | 规避未来商业化风险 |
| **架构可视化** | 引入 ABP Studio 风格的依赖图、CI 中自动生成 PNG | 架构"可见" |
| **CLAUDE.md / AI 助手** | 编码规范、目录约定、命名规则生成 AI 友好文档 | AI 协作效率提升 |

**交付物**:商业化开源栈(Vogen + Wolverine + Carter + NetArchTest + Aspire)覆盖全部 5 个核心能力。

### 关键决策表

| 能力维度 | 当前 | 2026 升级后 | 依赖类库 |
|---|---|---|---|
| 强类型 ID | record struct(手写) | 编译期生成 | Vogen |
| 消息传递 | MediatR + 反射 | 编译期生成 | Wolverine |
| 端点组织 | 静态调用 | ICarterModule | Carter |
| 微服务编排 | docker-compose / Aspire 13 | 声明式 AppHost | .NET Aspire 13 |
| 分布式事务 | 手工 Saga | 框架级 Saga | Wolverine Saga |
| 架构治理 | Code Review | 编译期红线 | NetArchTest |
| 微服务参考 | — | 新 eShop 借鉴 | dotnet/eShop |
| DDD 基类 | 自研 | 借鉴 ABP / eShop 自研 | — |
| 多租户 | 手写 | 框架级 | Wolverine 6.21+ / 自研 |
| 错误返回 | 异常 + Result | Result 模式 | Ardalis.Result / 自研 |

---

## 风险与缓解

1. **Wolverine 团队核心人物(单一驱动)风险** → 关键模块在 DDDJNet 内做"接口隔离层",万一上游停摆可换 Brighter / Rebus
2. **Vogen 源生成对 IDE 性能影响** → 用 partial 类分布定义,限定 TFM
3. **NetArchTest 在 .NET 10 上 Mono.Cecil 偶发崩溃** → NeVeSpl Enhanced Edition 提供替代实现
4. **Aspire 仍在快速迭代** → 仅用其稳定 API(AppHost / Service Discovery / OpenTelemetry),不依赖其 deploy CLI

---

## 总结

经过对 10 个代表性框架的研究,我们为 DDDJNet 2026 升级提炼出一条清晰主线:

> **以 Vogen 保证类型安全、以 NetArchTest 保证架构纪律、以 Carter + Wolverine + Aspire 三件套保证现代 .NET 工程化生产力,借鉴 ABP / eShopOnContainers / eShop 的"领域 + 基础设施分离"思想,避开 MassTransit v9 商业化陷阱,构建一套"开源、MIT、AOT 友好、CI 红线化"的下一代 DDD 微服务栈。**

---

**最后更新**:2026-08-08  
**作者**:DDDJNet 架构组  
**许可**:MIT(同 DDDJNet 项目)
