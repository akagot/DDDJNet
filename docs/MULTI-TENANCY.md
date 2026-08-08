<div align="center">

# 🏢 DDDJNet 多租户完全指南

### 一篇把"租户隔离 / 路由 / 迁移"讲透的文章

</div>

---

> **一句话定位**：从 `HeaderTenantResolver` 到 EF Core 全局过滤器，让"一行 Header 决定千万级数据可见性"成为可能。

---

## 📑 目录

- [1. 什么是多租户（SaaS）](#1-什么是多租户saas)
- [2. 三种隔离模式横向对比](#2-三种隔离模式横向对比)
- [3. 租户解析策略](#3-租户解析策略)
- [4. DDDJNet 的 `HeaderTenantResolver` 详解](#4-dddjnet-的-headertenantresolver-详解)
- [5. EF Core 全局查询过滤器](#5-ef-core-全局查询过滤器)
- [6. 自动 TenantId 写入（SaveChanges 拦截器）](#6-自动-tenantid-写入savechanges-拦截器)
- [7. 多租户实战代码](#7-多租户实战代码)
- [8. 跨租户数据迁移](#8-跨租户数据迁移)
- [9. 反模式（千万别这么干）](#9-反模式千万别这么干)
- [10. 参考链接](#10-参考链接)

---

## 1. 什么是多租户（SaaS）

> **多租户 = 一套服务运行 N 个"客户"，客户间数据互不可见。**

最经典案例：钉钉、飞书、Salesforce、Notion——一个实例服务成千上万家公司的数据。

### 1.1 三个核心问题

| # | 问题 | 解决 |
|---|------|------|
| 1 | **怎么识别租户？** | 从 Header / JWT / 子域名解析 |
| 2 | **怎么隔离数据？** | EF Core 全局过滤器 / Schema 隔离 / 物理库 |
| 3 | **怎么自动注入 TenantId？** | SaveChanges 拦截器 |

### 1.2 适合多租户的场景

- ✅ SaaS 平台（CRM / ERP / OA / 客服系统）
- ✅ 多企业共用一个后台
- ✅ 灰度发布：A 租户用 v1，B 租户用 v2
- ❌ 单一企业内部系统（不需要多租户）

---

## 2. 三种隔离模式横向对比

| 维度 | **共享库 + TenantId 列** ⭐ | Schema-per-Tenant | Database-per-Tenant |
|------|---------------------------|-------------------|----------------------|
| **隔离强度** | ⚠️ 应用层负责 | ✅ DB 层 | ✅✅ 物理隔离 |
| **迁移成本** | 🟢 低 | 🟡 中 | 🔴 高 |
| **租户数上限** | 10000+ | 1000+ | 100- |
| **合规 / 数据本地化** | ⚠️ 难做 | ✅ 可分国 | ✅ 强 |
| **成本** | 🟢 单库 | 🟡 多 Schema | 🔴 多库 |
| **跨租户查询** | 🟢 简单 | 🟡 中等 | 🔴 难 |
| **性能** | 🟢 优秀 | 🟢 优秀 | 🟢 优秀 |
| **典型用户** | 钉钉、Notion、Slack | 部分大型 SaaS | 金融 / 医疗 |

> **DDDJNet 立场**：**默认共享库 + TenantId 列**（Finbuckle 模式），需要 Schema/库隔离可扩展。

---

## 3. 租户解析策略

### 3.1 四大策略

| 策略 | 适用 | 优点 | 缺点 |
|------|------|------|------|
| **Header** `X-Tenant-Id` | API 直连、移动端 | 简单、显式 | 客户端必须传 |
| **JWT Claim** `tenant_id` | 登录后调用 | 与认证统一 | 切换租户要换 token |
| **子域名** `acme.api.com` | 公开 Web、嵌入式 SaaS | 用户体验好 | 需 DNS / 证书 |
| **查询参数** `?tenant=acme` | 仅开发环境 | 调试方便 | ❌ 生产禁用 |

### 3.2 DDDJNet 怎么支持

`TenantResolutionStrategy` 枚举（位标志，可组合）：

```csharp
[Flags]
public enum TenantResolutionStrategy
{
    Header      = 1,
    JwtClaim    = 2,
    Subdomain   = 4,
    QueryString = 8,
    All = Header | JwtClaim | Subdomain | QueryString
}
```

> 📁 源码：`src/DDDJNet.Api/Common/TenantResolution.cs`

---

## 4. DDDJNet 的 `HeaderTenantResolver` 详解

### 4.1 解析流程

```
HTTP 请求进入
  │
  ├─ 1) Header:        X-Tenant-Id: acme     ──► 找到 → 返回
  │                                          │
  ├─ 2) JWT Claim:     user.tenant_id=acme   ──► 找到 → 返回
  │                                          │
  ├─ 3) Subdomain:     acme.api.com         ──► 提取 acme → 返回
  │                                          │
  └─ 4) Query:         ?tenant=acme          ──► 找到 → 返回
                                             │
                                             └─► 全部 miss → null
```

### 4.2 完整示例

```csharp
// Program.cs
builder.Services.AddSingleton<ITenantResolver>(_ =>
    new HeaderTenantResolver(TenantResolutionStrategy.All));

// 中间件
app.UseMiddleware<TenantResolutionMiddleware>();
```

### 4.3 中间件做了什么

```csharp
public sealed class TenantResolutionMiddleware
{
    public async Task InvokeAsync(HttpContext context,
        ITenantResolver resolver, ITenantContext tenantContext)
    {
        var tenantId = resolver.Resolve(context);
        if (!string.IsNullOrWhiteSpace(tenantId))
        {
            ((AsyncLocalTenantContext)tenantContext).SetTenant(tenantId);
            context.TraceIdentifier = $"{context.TraceIdentifier}|t={tenantId}";
        }
        await _next(context);
    }
}
```

> `AsyncLocal<T>` 跨 await 透传，**对 EF Core 全局过滤器友好**。

### 4.4 自定义解析器

```csharp
// 例子:从 Subdomain 中提取,但排除 "www" 和 "api"
public sealed class SubdomainTenantResolver : ITenantResolver
{
    public string? Resolve(HttpContext ctx)
    {
        var host = ctx.Request.Host.Host;
        var sub = host.Split('.')[0];
        return sub is "www" or "api" or "localhost" ? null : sub;
    }
}
```

---

## 5. EF Core 全局查询过滤器

### 5.1 核心原理

```csharp
// OnModelCreating
foreach (var entity in modelBuilder.Model.GetEntityTypes()
    .Where(t => typeof(IMultiTenant).IsAssignableFrom(t.ClrType)))
{
    entity.AddQueryFilter<IMultiTenant>(e =>
        e.TenantId == _tenantContext.CurrentTenantId);
}
```

EF Core 8+ 会把上面这行翻译成 `WHERE TenantId = @__tenantId_0` 加到每条 SQL。

### 5.2 接口约定

```csharp
// Domain/SeedWork/IMultiTenant.cs
public interface IMultiTenant
{
    string TenantId { get; set; }
}

// 实体
public sealed class Order : AggregateRoot<OrderId>, IMultiTenant
{
    public string TenantId { get; set; } = default!;
    // ... 其他字段
}
```

### 5.3 架构测试

```csharp
[Fact]
public void MultiTenant_Entities_Should_Have_TenantId()
{
    var result = Types.InAssembly(typeof(Order).Assembly)
        .That().ImplementInterface<IMultiTenant>()
        .Should().HaveProperty("TenantId")
        .AssertIsSuccessful();
}
```

### 5.4 显式跨租户查询

> 某些运维场景（如客服系统）需要看所有租户数据：

```csharp
// 1) 临时绕过过滤器
ctx.Orders.IgnoreQueryFilters().ToList();

// 2) 切换租户上下文
using (tenantContext.UseTenant("acme"))
{
    var orders = await ctx.Orders.ToListAsync();
}
```

---

## 6. 自动 TenantId 写入（SaveChanges 拦截器）

### 6.1 为什么需要

`AddAsync(order)` 时如果忘了 `order.TenantId = ...`，数据会"漏租户"，全局过滤器查不到，但数据真在 DB 里——**最阴险的 bug**。

### 6.2 拦截器实现

```csharp
public sealed class TenantSaveChangesInterceptor : SaveChangesInterceptor
{
    private readonly ITenantContext _tenant;

    public TenantSaveChangesInterceptor(ITenantContext tenant) => _tenant = tenant;

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData e, InterceptionResult<int> r)
    {
        InjectTenant(e.Context!);
        return base.SavingChanges(e, r);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData e, InterceptionResult<int> r, CancellationToken ct = default)
    {
        InjectTenant(e.Context!);
        return base.SavingChangesAsync(e, r, ct);
    }

    private void InjectTenant(DbContext ctx)
    {
        var tenantId = _tenant.CurrentTenantId;
        if (string.IsNullOrEmpty(tenantId)) return;

        foreach (var entry in ctx.ChangeTracker.Entries<IMultiTenant>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    if (string.IsNullOrEmpty(entry.Entity.TenantId))
                        entry.Entity.TenantId = tenantId;
                    break;
            }
        }
    }
}
```

### 6.3 注册

```csharp
builder.Services.AddSingleton<TenantSaveChangesInterceptor>();
builder.Services.AddDbContext<AppDbContext>((sp, opt) =>
    opt.UseNpgsql(connStr)
       .AddInterceptors(sp.GetRequiredService<TenantSaveChangesInterceptor>()));
```

---

## 7. 多租户实战代码

### 7.1 从零开始一个租户系统

```csharp
// 1) 实体
public class Project : AggregateRoot<ProjectId>, IMultiTenant
{
    public string TenantId { get; set; } = default!;
    public string Name { get; private set; } = default!;
}

// 2) 仓储
public interface IProjectRepository : IRepository<Project, ProjectId>
{
    Task<Project?> GetByIdAsync(ProjectId id, CancellationToken ct);
}

// 3) ApplicationDbContext
public class AppDbContext : DbContext
{
    public DbSet<Project> Projects => Set<Project>();
    
    protected override void OnModelCreating(ModelBuilder b)
    {
        // 全局过滤器(自动给所有 IMultiTenant 加过滤)
        foreach (var e in b.Model.GetEntityTypes()
            .Where(t => typeof(IMultiTenant).IsAssignableFrom(t.ClrType)))
        {
            var method = typeof(ModelBuilderExtensions)
                .GetMethod(nameof(ModelBuilderExtensions.AddTenantFilter))!
                .MakeGenericMethod(e.ClrType);
            method.Invoke(null, new object[] { b, _tenant });
        }
    }
}

// 4) 端点
app.MapGet("/api/v1/projects", async (
    IProjectRepository repo, HttpContext ctx) =>
{
    var projects = await repo.ListAsync();
    return Results.Ok(projects);
});
// ↑ 上面 ListAsync 会自动只返回当前租户的数据
```

### 7.2 中间件 + 拦截器 + 全局过滤器 三件套

```text
┌──────────────────────────────────────────────────────────────┐
│ TenantResolutionMiddleware                                   │
│   - 解析 X-Tenant-Id (或 JWT/Subdomain)                    │
│   - 设置 AsyncLocalTenantContext                            │
└──────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌──────────────────────────────────────────────────────────────┐
│ ApplicationDbContext                                         │
│   - OnModelCreating: 加全局 QueryFilter                    │
│   - TenantSaveChangesInterceptor: 自动注入 TenantId        │
└──────────────────────────────────────────────────────────────┘
                              │
                              ▼
                  SQL: WHERE TenantId = 'acme'
```

### 7.3 切租户（管理后台场景）

```csharp
public class SwitchTenantMiddleware
{
    public async Task InvokeAsync(HttpContext ctx, ITenantContext tenant)
    {
        // 管理员用 ?as=other-tenant 临时切换(审计)
        if (ctx.Request.Query.TryGetValue("as", out var t))
        {
            if (ctx.User.IsInRole("Admin"))
                ((AsyncLocalTenantContext)tenant).SetTenant(t!);
        }
        await _next(ctx);
    }
}
```

---

## 8. 跨租户数据迁移

### 8.1 场景

- **客户合并**：租户 A 收购租户 B，要把 B 的数据合并到 A
- **租户迁移**：从"共享库"迁到独立 DB
- **租户删除**：满足合规要求（如 GDPR）

### 8.2 合并租户（脚本示例）

```sql
-- 1) 备份
CREATE TABLE orders_bak AS SELECT * FROM orders WHERE tenant_id = 'B';

-- 2) 修改 TenantId
UPDATE orders    SET tenant_id = 'A' WHERE tenant_id = 'B';
UPDATE order_items SET tenant_id = 'A' WHERE tenant_id = 'B';
-- ... 所有多租户表

-- 3) 处理 ID 冲突
--   - 如果用 UUID,直接 OK
--   - 如果用 int 自增,可能要重映射

-- 4) 校验
SELECT COUNT(*) FROM orders WHERE tenant_id = 'B';  -- 应为 0
```

### 8.3 迁移到独立库

```csharp
// 1) 创建目标库
await targetDb.Database.MigrateAsync();

// 2) 复制数据(分批,避免大事务)
const int batch = 1000;
int skip = 0;
while (true)
{
    var batchData = await sourceDb.Orders
        .Where(o => o.TenantId == "acme")
        .OrderBy(o => o.Id)
        .Skip(skip).Take(batch)
        .ToListAsync();

    if (!batchData.Any()) break;

    targetDb.Orders.AddRange(batchData);
    await targetDb.SaveChangesAsync();
    skip += batch;
}

// 3) 修改应用配置,指向新库
// 4) 下线旧数据(保留 30 天回滚期)
```

### 8.4 GDPR 删除

```csharp
// "被遗忘权":删除某租户全部数据
public async Task HardDeleteTenantAsync(string tenantId, CancellationToken ct)
{
    await using var tx = await _db.Database.BeginTransactionAsync(ct);

    foreach (var entity in _db.Model.GetEntityTypes()
        .Where(t => typeof(IMultiTenant).IsAssignableFrom(t.ClrType)))
    {
        var method = typeof(DbContextExtensions)
            .GetMethod(nameof(DbContextExtensions.HardDeleteByTenant))!
            .MakeGenericMethod(entity.ClrType);
        await (Task)method.Invoke(null, new object[] { _db, tenantId, ct })!;
    }

    await _db.SaveChangesAsync(ct);
    await tx.CommitAsync(ct);
}
```

---

## 9. 反模式（千万别这么干）

| ❌ 反模式 | 💥 后果 | ✅ 正确做法 |
|----------|--------|------------|
| `WHERE TenantId = ...` 写在每个 Repository | 容易漏 | **全局 QueryFilter** |
| 让前端传完整 SQL | 灾难 | **前端永远不感知 TenantId** |
| 缓存 Key 不带租户 | 数据跨租户泄露 | `t:{tenant}:order:{id}` |
| 用 `IgnoreQueryFilters()` 不打日志 | 静默越权 | 强制加审计日志 |
| 跨租户 join 视图 | 难维护 | 用 Saga / 事件总线跨服务 |
| 把 tenant 写 JWT 后永不刷新 | 切换租户失效 | access_token 5 分钟过期 |
| Schema 隔离不批量更新索引 | 索引数爆炸 | 用 partial index |
| 共享库又给某些租户独立连接 | 复杂度爆炸 | 一刀切: 共享 or 独立 |

---

## 10. 参考链接

- 📘 [Finbuckle.MultiTenant](https://www.finbuckle.com/MultiTenant) — .NET 圈最流行的多租户库
- 📘 [ABP Multi-Tenancy](https://docs.abp.io/en/abp/latest/Multi-Tenancy) — ABP 的多租户文档
- 📘 [EF Core 全局过滤器](https://learn.microsoft.com/ef/core/querying/filters)
- 📘 [SaaS 架构模式](https://docs.microsoft.com/azure/architecture/guide/saas-multitenant-solutions/)
- 📘 [DDDJNet 租户解析源码](https://github.com/dddjnet/dddjnet/blob/main/src/DDDJNet.Api/Common/TenantResolution.cs)

---

<div align="center">

**多租户不是技术问题，是产品问题。** 先想清楚"租户之间是什么关系"，再写代码。🏢

[⬅️ 返回文档导航](./INDEX.md) · [🔄 Outbox 模式](./OUTBOX.md) · [🛡️ 安全最佳实践](./SECURITY.md)

</div>
