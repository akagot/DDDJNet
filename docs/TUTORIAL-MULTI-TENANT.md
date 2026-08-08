<div align="center">

# 🏢 TUTORIAL-MULTI-TENANT.md

# 15 分钟接入多租户

**给已有 DDDJNet 应用加 HeaderTenantResolver · 包含 EF Core 全局过滤器 · 隔离测试 · 跨租户查询**

</div>

> 多租户(Multi-Tenancy)是 SaaS 系统的标配——"一个应用服务多个客户,客户之间数据互不可见"。
>
> DDDJNet 已经把多租户的所有"零件"都做出来了:**`IMultiTenant` 接口、`ITenantContext`、`HeaderTenantResolver`、`TenantResolutionMiddleware`**。你只需要花 15 分钟把它们"插上"到自己的应用里。

---

## 📑 目录

- [🎯 目标 & 架构图](#-目标--架构图)
- [⏱️ 时间预估 & 步骤地图](#️-时间预估--步骤地图)
- [第 1 步:确认 DDDJNet 框架已支持](#第-1-步确认-dddjnet-框架已支持)
- [第 2 步:业务实体继承 `IMultiTenant`](#第-2-步业务实体继承-imultitenant)
- [第 3 步:EF Core 全局查询过滤器](#第-3-步ef-core-全局查询过滤器)
- [第 4 步:配置 `HeaderTenantResolver` + 中间件](#第-4-步配置-headertenantresolver--中间件)
- [第 5 步:多租户感知的时间提供者 + 审计](#第-5-步多租户感知的时间提供者--审计)
- [第 6 步:写测试验证隔离](#第-6-步写测试验证隔离)
- [第 7 步:跨租户查询处理](#第-7-步跨租户查询处理)
- [🚧 实战场景:平台运营后台](#-实战场景平台运营后台)
- [🛠️ 常见错误](#%EF%B8%8F-常见错误)

---

## 🎯 目标 & 架构图

### 业务目标

我们要让 DDDJNet 的 `Order`、`Customer`、`Product` 这些聚合根**自动按租户隔离**:

- 租户 A 的管理员登录后,只能看到/操作租户 A 的数据
- 租户 B 的管理员登录后,只能看到/操作租户 B 的数据
- 平台超级管理员(运营后台)可以跨租户查询(显式 opt-in)

### 架构图

```
                HTTP Request
                     │  X-Tenant-Id: acme
                     ▼
        ┌─────────────────────────────┐
        │ TenantResolutionMiddleware  │  ◄── 解析出 TenantId
        └─────────────┬───────────────┘
                      │ 设置 AsyncLocal TenantContext
                      ▼
        ┌─────────────────────────────┐
        │  ASP.NET Core Pipeline     │
        │  (Auth → Endpoints)         │
        └─────────────┬───────────────┘
                      │
                      ▼
        ┌─────────────────────────────┐
        │  MediatR Handler            │
        │  → 聚合根.Order.Create()    │  ◄── 聚合根不知道多租户,业务逻辑不变
        └─────────────┬───────────────┘
                      │ SaveChanges
                      ▼
        ┌─────────────────────────────┐
        │  ApplicationDbContext       │
        │  ├─ OutboxInterceptor        │
        │  └─ TenantSaveChangesInterceptor (自动写 TenantId) ◄── 新增
        └─────────────┬───────────────┘
                      │
                      ▼
        ┌─────────────────────────────┐
        │  PostgreSQL                 │
        │  customers / orders / ...   │  每行带 tenant_id 列
        └─────────────────────────────┘

        读侧:EF Core Global Query Filter
        WHERE TenantId = @current_tenant_id   ◄── 自动注入,业务代码无感
```

---

## ⏱️ 时间预估 & 步骤地图

| 步骤 | 内容 | 预计耗时 |
|------|------|---------|
| 第 1 步 | 确认框架支持 | 1 分钟 |
| 第 2 步 | 业务实体继承 `IMultiTenant` | 3 分钟 |
| 第 3 步 | EF Core 全局过滤器 | 3 分钟 |
| 第 4 步 | 配置 `HeaderTenantResolver` + 中间件 | 2 分钟 |
| 第 5 步 | 多租户感知的时间提供者 + 审计 | 2 分钟 |
| 第 6 步 | 写测试验证隔离 | 3 分钟 |
| 第 7 步 | 跨租户查询 | 1 分钟 |
| **合计** | — | **≈ 15 分钟** |

---

## 第 1 步:确认 DDDJNet 框架已支持

DDDJNet **已经内置**了所有需要的零件。先快速过一下:

### 1.1 框架接口(`DDDJNet.Domain/SeedWork/IMultiTenant.cs`)

```csharp
namespace DDDJNet.Domain.SeedWork;

/// <summary>多租户实体标记接口。</summary>
public interface IMultiTenant
{
    /// <summary>租户 Id(隔离单位,可为 Id / 字符串 / Guid)。</summary>
    string TenantId { get; set; }
}

/// <summary>当前租户上下文(AsyncLocal 实现,跨请求隔离)。</summary>
public interface ITenantContext
{
    string? CurrentTenantId { get; }
    bool HasTenant => CurrentTenantId is not null;
}

public sealed class AsyncLocalTenantContext : ITenantContext
{
    private static readonly AsyncLocal<string?> _current = new();
    public string? CurrentTenantId => _current.Value;
    public void SetTenant(string? tenantId) => _current.Value = tenantId;
}
```

### 1.2 解析器(`DDDJNet.Api/Common/TenantResolution.cs`)

```csharp
// 4 种解析策略,按优先级回退
[Flags]
public enum TenantResolutionStrategy
{
    Header = 1,       // X-Tenant-Id header
    JwtClaim = 2,      // JWT tenant_id claim
    Subdomain = 4,     // acme.api.dddjnet.com → acme
    QueryString = 8,   // ?tenant=acme (dev only)
    All = Header | JwtClaim | Subdomain | QueryString
}

public sealed class HeaderTenantResolver : ITenantResolver
{
    public string? Resolve(HttpContext httpContext) { /* ... */ }
}

public sealed class TenantResolutionMiddleware
{
    public async Task InvokeAsync(
        HttpContext context,
        ITenantResolver resolver,
        ITenantContext tenantContext)
    {
        var tenantId = resolver.Resolve(context);
        if (!string.IsNullOrWhiteSpace(tenantId))
        {
            if (tenantContext is AsyncLocalTenantContext als)
                als.SetTenant(tenantId);
            context.TraceIdentifier = $"{context.TraceIdentifier}|t={tenantId}";
        }
        await _next(context);
    }
}
```

> ✅ **你已经拥有**:`IMultiTenant` / `ITenantContext` / `AsyncLocalTenantContext` / `ITenantResolver` / `HeaderTenantResolver` / `TenantResolutionStrategy` / `TenantResolutionMiddleware` ——**7 个零依赖零件**。下面 6 步只是把它们"插上"到你的业务代码里。

---

## 第 2 步:业务实体继承 `IMultiTenant`

### 2.1 把现有聚合根改成多租户

打开 `src/DDDJNet.Domain/Ordering/Customers/Customer.cs`,加一行:

```csharp
public class Customer : AggregateRoot<CustomerId>, IAuditableEntity, IMultiTenant
{
    // ... 现有字段

    /// <summary>租户 Id(由 TenantResolutionMiddleware 在请求进入时自动设置)。</summary>
    public string TenantId { get; set; } = string.Empty;
}
```

同样地:

- `Order` 加 `public string TenantId { get; set; } = string.Empty;`
- `Product` 加 `public string TenantId { get; set; } = string.Empty;`
- `InventoryItem` 加
- `Coupon` 加

> 💡 **小贴士**:把 `string.Empty` 放在初始化里,EF Core 不会报 nullable 警告。

### 2.2 简化做法:扩展一个基类

如果你嫌每个实体都加一行太烦,可以加一个多租户实体基类:

> **文件**:`src/DDDJNet.Domain/SeedWork/MultiTenantEntity.cs` (新增)

```csharp
namespace DDDJNet.Domain.SeedWork;

/// <summary>
/// 多租户实体基类。让 <see cref="IMultiTenant"/> 的 <c>TenantId</c> 属性有默认实现,
/// 业务实体继承即可,不用每个都手写一遍。
/// </summary>
public abstract class MultiTenantEntity<TId> : Entity<TId>, IMultiTenant
    where TId : notnull
{
    /// <inheritdoc/>
    public string TenantId { get; set; } = string.Empty;
}
```

然后让聚合根继承它:

```csharp
// Before:
public class Order : AggregateRoot<OrderId>, IAuditableEntity

// After:
public class Order : AggregateRoot<OrderId>, IAuditableEntity
{
    public string TenantId { get; set; } = string.Empty;  // 或者继承 MultiTenantEntity
}
```

> ⚠️ **注意**:`AggregateRoot<TId>` 已经继承 `Entity<TId>`,而 `MultiTenantEntity<TId>` 也是 `Entity<TId>` 子类。C# 不支持多继承,二选一:**要么**直接实现 `IMultiTenant`(像上面那样),**要么**改造 `AggregateRoot<TId>` 让它实现 `IMultiTenant`。
>
> 推荐选第一个,保持 `AggregateRoot<TId>` 的"纯净"——并不是所有聚合根都该多租户(平台级聚合根、统计聚合根就是单租户的)。

---

## 第 3 步:EF Core 全局查询过滤器

> 全局过滤器(Global Query Filter)是 EF Core 6+ 的内置能力:**自动给所有 LINQ 查询加 WHERE 条件**,业务代码完全无感。

### 3.1 改造 `ApplicationDbContext`

> **文件**:`src/DDDJNet.Infrastructure/Persistence/ApplicationDbContext.cs`

在构造函数里注入 `ITenantContext`,然后在 `OnModelCreating` 里给所有 `IMultiTenant` 实体加过滤器。

```csharp
using DDDJNet.Application.Common.Interfaces;
using DDDJNet.Domain.Coupons;
using DDDJNet.Domain.Inventory.Items;
using DDDJNet.Domain.Ordering.Customers;
using DDDJNet.Domain.Ordering.Orders;
using DDDJNet.Domain.Ordering.Products;
using DDDJNet.Domain.Outbox;
using DDDJNet.Domain.SeedWork;
using DDDJNet.Infrastructure.Persistence.Configurations;
using DDDJNet.Infrastructure.Persistence.Interceptors;
using Microsoft.EntityFrameworkCore;

namespace DDDJNet.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IApplicationDbContext, IUnitOfWork
{
    private readonly DomainEventDispatchInterceptor _domainEventDispatchInterceptor;
    private readonly ITenantContext _tenantContext;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        DomainEventDispatchInterceptor domainEventDispatchInterceptor,
        ITenantContext tenantContext) : base(options)
    {
        _domainEventDispatchInterceptor = domainEventDispatchInterceptor;
        _tenantContext = tenantContext;
    }

    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
    public DbSet<Coupon> Coupons => Set<Coupon>();
    public DbSet<CouponClaim> CouponClaims => Set<CouponClaim>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    IUnitOfWork IApplicationDbContext.UnitOfWork => this;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        // ──────── 多租户全局过滤器 ────────
        ApplyMultiTenantFilters(modelBuilder);

        base.OnModelCreating(modelBuilder);
    }

    /// <summary>
    /// 给所有 <see cref="IMultiTenant"/> 实体加全局查询过滤器:
    /// 自动按当前租户 Id 过滤。
    /// </summary>
    private void ApplyMultiTenantFilters(ModelBuilder modelBuilder)
    {
        // 扫描所有 IMultiTenant 实体类型
        var tenantEntityTypes = modelBuilder.Model
            .GetEntityTypes()
            .Where(t => typeof(IMultiTenant).IsAssignableFrom(t.ClrType))
            .ToList();

        foreach (var entityType in tenantEntityTypes)
        {
            // 构造表达式:t => t.TenantId == _tenantContext.CurrentTenantId
            var parameter = System.Linq.Expressions.Expression.Parameter(entityType.ClrType, "t");
            var tenantProperty = System.Linq.Expressions.Expression.Property(parameter, nameof(IMultiTenant.TenantId));
            var tenantContextProperty = System.Linq.Expressions.Expression.Property(
                System.Linq.Expressions.Expression.Constant(_tenantContext),
                nameof(ITenantContext.CurrentTenantId));
            var equals = System.Linq.Expressions.Expression.Equal(tenantProperty, tenantContextProperty);
            var lambda = System.Linq.Expressions.Expression.Lambda(equals, parameter);

            modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
        }
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.AddInterceptors(_domainEventDispatchInterceptor);
    }

    async Task<int> IUnitOfWork.SaveChangesAsync(CancellationToken cancellationToken) =>
        await base.SaveChangesAsync(cancellationToken);
}
```

### 3.2 自动写入 TenantId(可选)

> 让 SaveChanges 时**自动**给新插入的 `IMultiTenant` 实体写 TenantId,业务代码不用手动 `.TenantId = ...`。

> **文件**:`src/DDDJNet.Infrastructure/Persistence/Interceptors/TenantSaveChangesInterceptor.cs` (新增)

```csharp
using DDDJNet.Domain.SeedWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace DDDJNet.Infrastructure.Persistence.Interceptors;

/// <summary>
/// 自动给新插入 / 修改的 <see cref="IMultiTenant"/> 实体写 TenantId。
/// 业务代码完全无感,不用每个 Create 都写一行 <c>entity.TenantId = ...</c>。
/// </summary>
public sealed class TenantSaveChangesInterceptor(
    ITenantContext tenantContext) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData, InterceptionResult<int> result)
    {
        StampTenant(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken ct = default)
    {
        StampTenant(eventData.Context);
        return base.SavingChangesAsync(eventData, result, ct);
    }

    private void StampTenant(DbContext? context)
    {
        if (context is null) return;
        var currentTenant = tenantContext.CurrentTenantId;
        if (string.IsNullOrWhiteSpace(currentTenant)) return; // 平台级操作

        foreach (var entry in context.ChangeTracker.Entries<IMultiTenant>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    if (string.IsNullOrWhiteSpace(entry.Entity.TenantId))
                        entry.Entity.TenantId = currentTenant;
                    break;
                // 修改态不改 TenantId(防止误改)
            }
        }
    }
}
```

> **文件**:`src/DDDJNet.Infrastructure/DependencyInjection.cs` —— 注册拦截器:

```csharp
services.AddScoped<TenantSaveChangesInterceptor>();

services.AddDbContext<ApplicationDbContext>((sp, options) =>
{
    options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"));
    options.AddInterceptors(
        sp.GetRequiredService<DomainEventDispatchInterceptor>(),
        sp.GetRequiredService<OutboxSaveChangesInterceptor>(),
        sp.GetRequiredService<TenantSaveChangesInterceptor>());   // 新增
});
```

> **文件**:`src/DDDJNet.Infrastructure/DependencyInjection.cs` —— 注册 `ITenantContext`:

```csharp
services.AddSingleton<ITenantContext, AsyncLocalTenantContext>();
```

---

## 第 4 步:配置 `HeaderTenantResolver` + 中间件

> **文件**:`src/DDDJNet.Api/Program.cs`

在管道最前面(在 `ExceptionHandlingMiddleware` 之后)挂多租户解析:

```csharp
var builder = WebApplication.CreateBuilder(args);

// ... 现有 builder 配置 ...

// 注册多租户
builder.Services.AddSingleton<ITenantContext, AsyncLocalTenantContext>();
builder.Services.AddSingleton<ITenantResolver>(_ =>
    new HeaderTenantResolver(TenantResolutionStrategy.All));  // 4 种策略都启用

var app = builder.Build();

// 1. 异常处理(在最前)
app.UseMiddleware<ExceptionHandlingMiddleware>();

// 2. 多租户解析(必须在 Endpoints 之前)
app.UseDDDJNetTenantResolution();

// 3. 业务端点
app.MapOrderEndpoints();
app.MapProductEndpoints();
app.MapCustomerEndpoints();
app.MapInventoryEndpoints();
app.MapCouponEndpoints();
app.MapPaymentEndpoints();
```

### 4.1 选择解析策略

按你的安全要求选:

```csharp
// 只用 Header(最常见,API 场景)
new HeaderTenantResolver(TenantResolutionStrategy.Header)

// 用 Header + JWT Claim(更安全)
new HeaderTenantResolver(TenantResolutionStrategy.Header | TenantResolutionStrategy.JwtClaim)

// 用 Subdomain(适合 SaaS 多域名:acme.dddjnet.com)
new HeaderTenantResolver(TenantResolutionStrategy.Subdomain)

// 全开(开发环境,千万别上生产)
new HeaderTenantResolver(TenantResolutionStrategy.All)
```

### 4.2 验证生效

启动 API,然后用 curl 测:

```bash
# 不带 X-Tenant-Id header → tenant context 为 null
curl -s http://localhost:5000/api/v1/orders
# 所有 IMultiTenant 实体的查询都会返回空(因为 TenantId 永远 null != 任何字符串)

# 带 X-Tenant-Id: acme
curl -s http://localhost:5000/api/v1/orders -H "X-Tenant-Id: acme"
# 只返回 TenantId = "acme" 的订单
```

---

## 第 5 步:多租户感知的时间提供者 + 审计

> 多租户环境下,审计日志要带 `TenantId`,这样运营排查"昨天 Acme 客户做了什么"才有线索。

### 5.1 审计日志拦截器

> **文件**:`src/DDDJNet.Infrastructure/Persistence/Interceptors/AuditSaveChangesInterceptor.cs` (新增)

```csharp
using DDDJNet.Domain.SeedWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace DDDJNet.Infrastructure.Persistence.Interceptors;

/// <summary>
/// 自动审计:
/// - CreatedOn / UpdatedOn 由 IDateTimeProvider 填
/// - CreatedBy / UpdatedBy 由 ICurrentUser 填
/// - TenantId 由 ITenantContext 填
/// 业务代码无感。
/// </summary>
public sealed class AuditSaveChangesInterceptor(
    IDateTimeProvider clock,
    ICurrentUser currentUser,
    ITenantContext tenantContext) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData, InterceptionResult<int> result)
    {
        Stamp(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken ct = default)
    {
        Stamp(eventData.Context);
        return base.SavingChangesAsync(eventData, result, ct);
    }

    private void Stamp(DbContext? context)
    {
        if (context is null) return;
        var now = clock.UtcNow;
        var userId = currentUser.UserId ?? "anonymous";
        var tenantId = tenantContext.CurrentTenantId;

        foreach (var entry in context.ChangeTracker.Entries())
        {
            // 1. 审计字段
            if (entry.Entity is IAuditableEntity auditable)
            {
                if (entry.State == EntityState.Added && auditable.CreatedOn == default)
                    auditable.CreatedOn = now;
                if (entry.State is EntityState.Added or EntityState.Modified)
                    auditable.UpdatedOn = now;
            }

            // 2. 多租户字段
            if (entry.Entity is IMultiTenant mt && entry.State == EntityState.Added
                && string.IsNullOrWhiteSpace(mt.TenantId) && !string.IsNullOrWhiteSpace(tenantId))
            {
                mt.TenantId = tenantId;
            }
        }
    }
}
```

注册到 `DependencyInjection.cs`:

```csharp
services.AddScoped<AuditSaveChangesInterceptor>();
// ... 加到 AddInterceptors(...)
```

---

## 第 6 步:写测试验证隔离

### 6.1 单元测试:验证多租户隔离

> **文件**:`tests/DDDJNet.Tests/MultiTenantTests.cs`

```csharp
using DDDJNet.Domain.Ordering.Customers;
using DDDJNet.Domain.SeedWork;
using DDDJNet.Domain.Ordering.Orders;
using FluentAssertions;
using Xunit;

namespace DDDJNet.Tests;

/// <summary>多租户隔离的单元测试 —— 重点是"不同租户的数据不能混"。</summary>
public class MultiTenantTests
{
    private static readonly Guid OrderId = Guid.NewGuid();
    private static readonly Guid CustomerId = Guid.NewGuid();

    [Fact]
    public void 聚合根_设置TenantId后_可以被反查()
    {
        var order = Order.Place(
            customerId: CustomerId.From(CustomerId),
            currency: "CNY",
            lines: new[] { (ProductId: default(ProductId), ProductName: "iPhone", UnitPrice: Money.Of(100, "CNY"), Quantity: 1) }
        ).Value;

        order.TenantId = "acme";
        order.TenantId.Should().Be("acme");
    }

    [Fact]
    public void 两个不同租户的订单_它们的TenantId必须不同()
    {
        var acmeOrder = Order.Place(
            customerId: CustomerId.From(CustomerId),
            currency: "CNY",
            lines: new[] { (ProductId: default(ProductId), ProductName: "iPhone", UnitPrice: Money.Of(100, "CNY"), Quantity: 1) }
        ).Value;
        acmeOrder.TenantId = "acme";

        var betaOrder = Order.Place(
            customerId: CustomerId.From(CustomerId),
            currency: "CNY",
            lines: new[] { (ProductId: default(ProductId), ProductName: "MacBook", UnitPrice: Money.Of(100, "CNY"), Quantity: 1) }
        ).Value;
        betaOrder.TenantId = "beta";

        acmeOrder.TenantId.Should().NotBe(betaOrder.TenantId);
    }
}
```

### 6.2 集成测试:验证 EF Core 全局过滤器

> **文件**:`tests/DDDJNet.IntegrationTests/MultiTenantIsolationTests.cs`

```csharp
using System.Net;
using System.Net.Http.Json;
using DDDJNet.Api;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace DDDJNet.IntegrationTests;

/// <summary>验证多租户隔离在 HTTP 层端到端工作。</summary>
public class MultiTenantIsolationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public MultiTenantIsolationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private HttpClient CreateClientForTenant(string? tenantId)
    {
        var client = _factory.CreateClient();
        if (!string.IsNullOrWhiteSpace(tenantId))
            client.DefaultRequestHeaders.Add("X-Tenant-Id", tenantId);
        return client;
    }

    [Fact]
    public async Task Acme创建的订单_Beta租户看不到()
    {
        // Arrange: Acme 创建一个客户
        var acme = CreateClientForTenant("acme");
        var customerReq = new
        {
            name = "Acme User",
            email = "user@acme.com",
            province = "上海",
            city = "上海市",
            street = "浦东新区"
        };
        var customerResp = await acme.PostAsJsonAsync("/api/v1/customers", customerReq);
        customerResp.StatusCode.Should().Be(HttpStatusCode.Created);
        var customerDto = await customerResp.Content.ReadFromJsonAsync<CustomerDto>();

        // Act: Acme 下一个订单
        var productReq = new
        {
            name = "Acme Phone",
            sku = "ACME-PHONE-1",
            price = 100m,
            currency = "CNY"
        };
        var productResp = await acme.PostAsJsonAsync("/api/v1/products", productReq);
        var productDto = await productResp.Content.ReadFromJsonAsync<ProductDto>();

        var orderReq = new
        {
            customerId = customerDto!.Id,
            currency = "CNY",
            lines = new[] { new { productId = productDto!.Id, quantity = 1 } }
        };
        var orderResp = await acme.PostAsJsonAsync("/api/v1/orders", orderReq);
        orderResp.StatusCode.Should().Be(HttpStatusCode.Created);

        // Act: Beta 列出订单
        var beta = CreateClientForTenant("beta");
        var betaListResp = await beta.GetAsync("/api/v1/orders");
        var betaList = await betaListResp.Content.ReadFromJsonAsync<PagedResult<OrderDto>>();

        // Assert: Beta 看不到 Acme 的订单
        betaList!.Items.Should().NotContain(o => o.CustomerId == customerDto.Id);
    }

    [Fact]
    public async Task 不带X_Tenant_Id_header_查询应返回空()
    {
        // 没有 X-Tenant-Id,全局过滤器 currentTenantId = null,所有 IMultiTenant 实体的 TenantId != null
        var anon = CreateClientForTenant(null);
        var resp = await anon.GetAsync("/api/v1/orders");
        resp.StatusCode.Should().Be(HttpStatusCode.OK);

        var paged = await resp.Content.ReadFromJsonAsync<PagedResult<OrderDto>>();
        paged!.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task 同一租户的请求_可以看到自己的数据()
    {
        var acme = CreateClientForTenant("acme");

        // 创建客户
        var customerReq = new
        {
            name = "Acme User 2",
            email = "u2@acme.com",
            province = "北京",
            city = "北京市",
            street = "朝阳区"
        };
        var customerResp = await acme.PostAsJsonAsync("/api/v1/customers", customerReq);
        var customerDto = await customerResp.Content.ReadFromJsonAsync<CustomerDto>();

        // 列出
        var listResp = await acme.GetAsync("/api/v1/customers");
        var list = await listResp.Content.ReadFromJsonAsync<PagedResult<CustomerDto>>();

        list!.Items.Should().Contain(c => c.Id == customerDto!.Id);
    }

    private sealed record CustomerDto(Guid Id, string Name, string Email);
    private sealed record ProductDto(Guid Id, string Name, string Sku);
    private sealed record OrderDto(Guid Id, Guid CustomerId, string Status, decimal Total, string Currency);
    private sealed record PagedResult<T>(IReadOnlyList<T> Items, int TotalCount, int Page, int PageSize);
}
```

### 6.3 跑测试

```bash
cd /workspace
dotnet test --filter "FullyQualifiedName~MultiTenant"
# 期望:Passed!
```

---

## 第 7 步:跨租户查询处理

> 平台超级管理员(运营后台)经常需要"跨租户"做数据分析、客服查询、审计。这种场景必须 **显式 opt-in**,不能默认就能跨。

### 7.1 用 `IgnoreQueryFilters` 临时绕过多租户

```csharp
// 仓储里:加一个 UseCrossTenant 标志
internal sealed class OrderRepository(ApplicationDbContext context)
    : Repository<Order, OrderId>(context), IOrderRepository
{
    public async Task<IReadOnlyList<Order>> ListForPlatformAsync(
        int page, int pageSize, CancellationToken ct = default)
    {
        // 跨租户:用 IgnoreQueryFilters() 绕开全局过滤器
        return await DbSet.IgnoreQueryFilters()
            .OrderByDescending(o => o.CreatedOn)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
    }
}
```

### 7.2 用单独的 Endpoint Module

> **文件**:`src/DDDJNet.Api/Endpoints/PlatformEndpoints.cs` (新增)

```csharp
using DDDJNet.Application.Ordering.Orders.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace DDDJNet.Api.Endpoints;

/// <summary>平台管理端点 —— 跨租户,只允许 [PlatformAdmin] 角色访问。</summary>
public static class PlatformEndpoints
{
    public static IEndpointRouteBuilder MapPlatformEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v{version:apiVersion}/platform")
            .WithTags("Platform")
            .RequireAuthorization("PlatformAdmin")   // 单独授权策略
            .WithOpenApi();

        group.MapGet("/orders", async (
            [AsParameters] ListOrdersRequest req, ISender sender, CancellationToken ct) =>
        {
            // 这里用 ListForPlatformAsync 而不是 ListAsync
            var result = await sender.Send(new ListOrdersForPlatformQuery(req.Page, req.PageSize), ct);
            return Results.Ok(result);
        });

        return app;
    }

    public sealed record ListOrdersRequest(int Page = 1, int PageSize = 50);
}
```

> **文件**:`src/DDDJNet.Api/Program.cs` —— 注册:

```csharp
app.MapPlatformEndpoints();   // 平台后台
```

### 7.3 授权策略

> **文件**:`src/DDDJNet.Api/Program.cs` —— 在 builder 阶段加:

```csharp
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("PlatformAdmin", policy =>
        policy.RequireClaim("role", "platform_admin"));
});
```

---

## 🚧 实战场景:平台运营后台

### 场景 1:SaaS 多商家平台(每商家一个租户)

```
acme.dddjnet.com    → TenantId = "acme"
beta.dddjnet.com    → TenantId = "beta"
admin.dddjnet.com   → 平台后台,需 [PlatformAdmin]
```

**配置**:

```csharp
new HeaderTenantResolver(TenantResolutionStrategy.Subdomain | TenantResolutionStrategy.Header)
```

**验证**:

```bash
# 商家后台
curl -H "Host: acme.dddjnet.com" http://localhost:5000/api/v1/orders
# 等价于
curl -H "X-Tenant-Id: acme" http://localhost:5000/api/v1/orders
```

### 场景 2:企业内部多部门(每部门一个租户)

```
X-Tenant-Id: hr
X-Tenant-Id: finance
X-Tenant-Id: engineering
```

**配置**:

```csharp
new HeaderTenantResolver(TenantResolutionStrategy.Header | TenantResolutionStrategy.JwtClaim)
```

### 场景 3:多租户 + 多语言(进阶)

```csharp
public interface IMultiLingualEntity
{
    Dictionary<string, string> LocalizedNames { get; }
}

// 在 CreateOrderHandler 里:
// 1. 解析 TenantId
// 2. 加载 TenantConfiguration(包含默认语言)
// 3. 用租户的语言返回响应
```

---

## 🛠️ 常见错误

### ❌ 错误 1:全局过滤器"吃掉"了不相关查询

**症状**:运营后台要查"所有租户的所有订单",但列表总是空。

**原因**:忘了 `IgnoreQueryFilters()`。

**解决**:

```csharp
// 跨租户查询必须显式声明
var allOrders = await DbSet.IgnoreQueryFilters()
    .Where(o => o.Status == OrderStatus.Pending)
    .ToListAsync(ct);
```

### ❌ 错误 2:异步上下文丢失 TenantId

**症状**:Web 请求内能拿到 TenantId,但在 `Task.Run` 或 `Thread` 里拿不到。

**原因**:`AsyncLocalTenantContext` 用 `AsyncLocal`,异步上下文切换会保留,**但** `Task.Run` 跳到线程池会丢失。

**解决**:

```csharp
// ❌ 错:Task.Run 跳到线程池
_ = Task.Run(() =>
{
    var tenant = tenantContext.CurrentTenantId; // null!
    DoWork(tenant);
});

// ✅ 对:用 await 保持异步上下文
await SomeAsyncWork(ct);

async Task SomeAsyncWork(CancellationToken ct)
{
    var tenant = tenantContext.CurrentTenantId; // 正确传递
    await DoWork(tenant, ct);
}
```

### ❌ 错误 3:迁移后老数据没 TenantId

**症状**:上线多租户后,老订单 `tenant_id` 是空字符串,所有租户都能看到。

**解决**:写一个数据修复脚本,按业务规则给老数据打租户标签。

```sql
-- 假设"acme"是默认租户
UPDATE customers SET tenant_id = 'acme' WHERE tenant_id = '' OR tenant_id IS NULL;
UPDATE orders SET tenant_id = 'acme' WHERE tenant_id = '' OR tenant_id IS NULL;
-- ... 其他表
```

### ❌ 错误 4:多租户索引没加

**症状**:数据量大了之后,全局过滤器的 `WHERE tenant_id = ?` 慢。

**原因**:没建联合索引。

**解决**:

```csharp
// EF Core Configuration 里
b.HasIndex(x => new { x.TenantId, x.Status });
b.HasIndex(x => new { x.TenantId, x.CreatedOn });
```

---

## 🎉 完成回顾

| 你加了什么 | 文件 | 作用 |
|------------|------|------|
| 实体继承 `IMultiTenant` | `Domain/*/Customer.cs`、`Order.cs`... | 标识"这个实体属于某个租户" |
| EF Core 全局过滤器 | `ApplicationDbContext.OnModelCreating` | 自动按租户过滤,业务无感 |
| `TenantSaveChangesInterceptor` | `Infrastructure/.../Interceptors/` | 自动写 TenantId |
| `AuditSaveChangesInterceptor` | `Infrastructure/.../Interceptors/` | 自动写 CreatedOn/UpdatedOn/TenantId |
| `HeaderTenantResolver` 配置 | `Program.cs` | 4 种解析策略可选 |
| `TenantResolutionMiddleware` 挂载 | `Program.cs` | 请求进入时设置 `ITenantContext` |
| 跨租户查询 | `IgnoreQueryFilters()` + `PlatformEndpoints` | 显式 opt-in |
| 多租户隔离测试 | `tests/DDDJNet.IntegrationTests/MultiTenantIsolationTests.cs` | 验证 Acme / Beta 互不可见 |
| 跨租户索引 | `b.HasIndex(x => new { x.TenantId, x.Status })` | 性能优化 |

**多租户 + DDD = 强强联合**:

- 租户隔离是**基础设施问题**,不该污染业务层
- 业务代码不用任何 `if (tenantContext.HasTenant) ...` 判断
- 跨租户查询**必须**显式声明,杜绝"漏一个 where"导致的数据泄露

---

## ⏭️ 下一步

- 想用 AI 生成多租户代码?👉 [TUTORIAL-MCP.md](./TUTORIAL-MCP.md)
- 想做支付 + 多租户?👉 [TUTORIAL-PAYMENT.md](./TUTORIAL-PAYMENT.md) 然后回来给 Payment 加 `IMultiTenant`
- 想看更深的模式?👉 [PATTERNS.md](./PATTERNS.md)
- 想把多租户上线生产?👉 [MICROSERVICES.md](./MICROSERVICES.md)

---

<div align="center">

⬅️ [返回 TUTORIAL.md](./TUTORIAL.md) · 💳 [TUTORIAL-PAYMENT.md](./TUTORIAL-PAYMENT.md) · 🤖 [TUTORIAL-MCP.md](./TUTORIAL-MCP.md)

**你的 SaaS 现在可以服务一万个客户了! 🎉**

</div>
