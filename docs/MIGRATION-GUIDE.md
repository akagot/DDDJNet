# 从其它框架迁移到 DDDJNet

> 如果你之前用过 ABP / Furion / jbogard MediatR / Ardalis CleanArch / eShopOnContainers,
> 这份文档帮你"无痛搬迁"。DDDJNet 的目标不是"锁死"你,而是"你来去自由"。

## 📑 目录

- [从 ABP 迁移](#从-abp-迁移)
- [从 Furion 迁移](#从-furion-迁移)
- [从 Ardalis CleanArch 迁移](#从-ardalis-cleanarch-迁移)
- [从 jbogard MediatR 模板迁移](#从-jbogard-mediatr-模板迁移)
- [从 eShopOnContainers 迁移](#从-eshoponcontainers-迁移)
- [从裸 EF Core / DDD 起步](#从裸-ef-core--ddd-起步)

---

## 从 ABP 迁移

ABP 是 .NET 圈最"重"的 DDD 框架,功能完备但学习曲线陡峭、深度依赖框架。
DDDJNet 走了相反的路:**只提供 30% 的"必要基础设施",剩下 70% 让代码直接可见**。

| ABP 概念 | DDDJNet 对应 | 差异 |
| --- | --- | --- |
| `AggregateRoot<TKey>` | `AggregateRoot<TId>` | DDDJNet 用强类型 Id(更安全) |
| `EntityDto<TKey>` | `record` / `sealed class` | DDDJNet 不强制 DTO 基类,鼓励使用 C# 12/14 `record` |
| `IRepository<T>` | `IRepository<T, TId>` 抽象 + EF 实现 | DDDJNet 默认实现基于 EF Core,但允许换 Dapper/MongoDB |
| `IApplicationService` | 普通 class + `IRequestHandler<,>` | DDDJNet 不发明"应用服务"基类,MediatR 一致体验 |
| `DomainEvent` 自动发布 | `RaiseDomainEvent(...)` + 进程内派发 | DDDJNet 进程内 `IDomainEvent` + 跨进程 `IIntegrationEvent` 二分 |
| `[Authorization]` 属性 | `IAuthorizationHandler` 标准 ASP.NET Core | DDDJNet 不绑架权限模型 |
| `MultiTenant` | `IMultiTenant` + `ITenantContext` + EF Core 全局过滤器 | DDDJNet 用 AsyncLocal 传递租户 |
| `AuditLogging` | `IAuditableEntity` + `AuditSaveChangesInterceptor` | DDDJNet 由拦截器自动填充 |
| `SoftDelete` | `ISoftDeletable` + `SoftDeleteSaveChangesInterceptor` | 同上 |
| `BackgroundJobs` | `IHostedService` / Aspire Worker | DDDJNet 不发明 Job 基类 |
| `SettingProvider` | `IOptions<T>` | 标准 .NET 模式 |
| `Localization` | `IStringLocalizer` | 标准 .NET 模式 |
| `PermissionDefinitionProvider` | `IAuthorizationPolicy` | 标准 .NET 模式 |
| `DistributedEventBus` | `Outbox` + `MassTransit` (可选) | DDDJNet 默认基于 Outbox,可插拔 |
| `UnitOfWork` | EF Core `DbContext` 自身 | DDDJNet 不发明 UoW,EF Core 已经做对了 |

**迁移步骤**:

1. **保留领域模型**:`AggregateRoot`、`Entity`、`ValueObject` 改名即可
2. **删除 `*AppService` 基类**:用 `IRequestHandler<,>` 替代
3. **删除 `*Manager` / `*DomainService`**:大多数都是"贫血 Service",应内联到聚合根
4. **删除 `[DependsOn(...)]` 模块声明**:用 .NET 标准 DI `Add*()` 替换
5. **删除 `IObjectMapper<T>`**:用 `Mapster` / `AutoMapper` 标准库
6. **替换 `IExternalUserLookupServiceProvider`**:用 `ICurrentUser`
7. **替换 `IDistributedEventBus.PublishAsync`**:用 `RaiseDomainEvent(IIntegrationEvent)`

---

## 从 Furion 迁移

Furion 中文社区影响力大,功能"一站式"齐全。DDDJNet 与其差异:

| Furion 概念 | DDDJNet 对应 | 差异 |
| --- | --- | --- |
| `[AppStartup]` | `Program.cs` + 显式 `Add*()` | DDDJNet 鼓励显式 DI,不要"约定优于配置" |
| `SqlSugar` / `EFCore` 双 ORM | EF Core 10 + Dapper 可选 | DDDJNet 默认 EF Core,ORM 切换更自由 |
| `SASToken` / `Jwt` 鉴权 | 标准 ASP.NET Core `JwtBearer` | 不绑架鉴权实现 |
| `IJsonSerializer` | `System.Text.Json` + `JsonSerializerContext` 源生成 | .NET 8+ 推荐 |
| `DataValidation` | `FluentValidation` | 业界标准 |
| `EventBus` | Outbox + MediatR | DDDJNet 走更"重"的可靠投递 |
| `ObjectMapper` | `Mapster` | 业界标准 |
| `RemoteRequest` | `HttpClient` + `Refit` | 不发明 RPC 抽象 |

**迁移步骤**:

1. 把 `[AppStartup]` 改为 `Program.cs` 显式 `AddDbContext` / `AddScoped`
2. 把 `SqlSugar` 查询改为 EF Core LINQ / `IQueryable`
3. 把 `IEventBus.Publish` 改为 `RaiseDomainEvent`
4. 把 `IJsonSerializer` 替换为 `JsonSerializer.Serialize(obj, MyJsonContext.Default.MyType)`
5. 利用 [Furion 文档结构](https://furion.net) 提取业务规则,但用 DDDJNet 重写技术实现

---

## 从 Ardalis CleanArch 迁移

Ardalis 模板与 DDDJNet 哲学最接近。**90% 概念可一一映射**。

| Ardalis 概念 | DDDJNet 对应 |
| --- | --- |
| `Ardalis.Specification` | `DDDJNet.Shared.Specifications.Specification<T>` / `QuerySpec<T>` |
| `Ardalis.Result` | `DDDJNet.Shared.Common.Result<T>` |
| `Ardalis.GuardClauses` | `DDDJNet.Shared.Common.Guard` |
| `Ardalis.SmartEnum` | `DDDJNet.Shared.Common.SmartEnum<T>` |
| `Ardalis.DomainEvents` | `AggregateRoot.RaiseDomainEvent(...)` + `IDomainEvent` |
| `Ardalis.ApiClient` | Refit / Kiota 客户端生成 |

**迁移步骤**:

1. `using Ardalis.*` → `using DDDJNet.Shared.*`
2. 命名空间重命名:`CleanArch.*` → `YourApp.*`
3. 把 `Ardalis.Specification` 的 `Include` 链改为 DDDJNet 的 `IQueryable` 链 + `ApplySpec`
4. `SpecificationEvaluator` 命名换成 DDDJNet 的 `EfSpecificationEvaluator.Instance`

> DDDJNet 的 Specification 更轻量,只支持 Where/OrderBy/Skip/Take/AsNoTracking。
> 如需 `Include` / `AsSplitQuery`,在仓储内部 `.Include(...)` 链式扩展即可。

---

## 从 jbogard MediatR 模板迁移

[Jason Taylor Clean Architecture](https://github.com/jasontaylordev/CleanArchitecture) 模板
使用 MediatR,DDDJNet 完美兼容,只需把 `using CleanArchitecture.*` 改名即可。

```diff
- using CleanArchitecture.Application.Common.Interfaces;
+ using YourApp.Application.Common.Interfaces;

- using CleanArchitecture.Domain.Common;
+ using DDDJNet.Domain.SeedWork;
```

`IApplicationDbContext` / `IDomainEvent` / `IEntity` 接口签名几乎一对一,迁移成本最低。

---

## 从 eShopOnContainers 迁移

⚠️ **eShopOnContainers 仓库已归档(2023-11),迁移到 DDDJNet = 升级到 .NET 10 + .NET Aspire**。

主要差异:

| eShopOnContainers | DDDJNet |
| --- | --- |
| `docker-compose` + 手写 k8s | .NET Aspire 13 + `aspire do publish` |
| 自定义 `EventBus` 抽象 | MassTransit / CAP / Wolverine 任选 |
| 手动健康检查 | `Microsoft.Extensions.Diagnostics.HealthChecks` |
| 手动 `appsettings.{Env}.json` | Aspire Service Discovery 自动注入 |
| `EntityConfiguration` 手动 | `IEntityTypeConfiguration<T>` + 程序集扫描 |

---

## 从裸 EF Core / DDD 起步

如果你已经有一个"手搓"的 DDD 项目,集成 DDDJNet 推荐顺序:

### Step 1: 引入 Shared 包

```xml
<PackageReference Include="DDDJNet.Shared" Version="1.0.0" />
```

把项目里手写的 `Result<T>` / `Guard` / `Specification<T>` 替换为 DDDJNet 提供的实现。
DDDJNet 的接口与 `Ardalis.*` / `ErrorOr` / `OneOf` 高度一致,通常是"改 using"即可。

### Step 2: 让聚合根继承 `AggregateRoot<TId>`

```diff
- public class Order : Entity
+ public class Order : AggregateRoot<OrderId>
  {
-     public List<object> DomainEvents { get; } = new();
+     // DomainEvents / AddDomainEvent 已由基类提供
  }
```

### Step 3: 引入 `Domain` 包并用 `IDomainEvent` / `IIntegrationEvent`

```diff
- public record OrderPlacedEvent(...) : INotification;  // MediatR
+ public record OrderPlacedDomainEvent(...) : DomainEvent;
+ public record OrderPlacedIntegrationEvent(...) : IntegrationEvent;
```

### Step 4: 引入 `Infrastructure` 包,启用拦截器

```csharp
builder.Services.AddDDDJNetDbContext<MyDbContext>(opt =>
    opt.UseNpgsql(connStr)
       .AddInterceptors(sp => new IInterceptor[]
       {
           new AuditSaveChangesInterceptor(sp.GetRequiredService<IDateTimeProvider>(),
                                            sp.GetRequiredService<ICurrentUser>()),
           new SoftDeleteSaveChangesInterceptor(sp.GetRequiredService<IDateTimeProvider>()),
           new OutboxSaveChangesInterceptor(sp.GetRequiredService<ILogger<OutboxSaveChangesInterceptor>>()),
       }));
```

### Step 5: 启动 Outbox/Inbox 后台服务

```csharp
builder.Services.AddHostedService<OutboxProcessor>();
builder.Services.AddHostedService<InboxProcessor>();
```

### Step 6: (可选)接 Aspire

```csharp
var builder = DistributedApplication.CreateBuilder(args);
builder.AddProject<Projects.MyApi>("api")
       .WithReference(builder.AddPostgres("pg").AddDatabase("mydb"))
       .WithReference(builder.AddRabbitMQ("mq"));
```

---

## 🛟 "逃生通道"

DDDJNet 故意把所有基础设施都做成"独立 NuGet 包" + "标准 .NET 抽象":

- **ORM 想换**?把 `ApplicationDbContext` 换成 Dapper / MongoDB 即可,业务层不动。
- **消息中间件想换**?`OutboxProcessor` / `InboxProcessor` 是 `IHostedService`,随便重写。
- **不喜欢 Aspire**?不用就行,`Program.cs` 跑 Kestrel 也行。
- **不喜欢 MediatR**?`IRequestHandler<,>` 是不依赖 MediatR 的标准接口,可换 Wolverine / 自写。

我们承诺:**任何 DDDJNet 提供的"基础设施",你都可以 1 天之内替换掉,业务代码零改动。**

---

## ❓ 迁移遇到问题?

- [GitHub Discussions / Q&A](https://github.com/your-org/DDDJNet/discussions/categories/q-a)
- [Discord 频道 #migration](https://discord.gg/dddjnet)
- 邮件:`migration@dddjnet.com`
