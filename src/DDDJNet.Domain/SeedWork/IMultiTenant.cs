namespace DDDJNet.Domain.SeedWork;

/// <summary>
/// 多租户(Multi-Tenancy)实体标记接口。
/// <para>
/// 业务上"哪些数据属于哪个租户"是常见诉求,框架统一抽象成 <see cref="TenantId"/>,
/// 配合 EF Core 的全局查询过滤器(Global Query Filter)即可实现"自动按当前租户隔离数据"。</para>
/// </summary>
public interface IMultiTenant
{
    /// <summary>租户 Id(隔离单位,可为 Id / 字符串 / Guid)。</summary>
    string TenantId { get; set; }
}

/// <summary>
/// 当前租户上下文 —— 在请求进入时(中间件/Action 过滤器)赋值,业务层直接注入读取。
/// <para>
/// 在基础设施层配合 EF Core 拦截器,SaveChanges 时自动给 <see cref="IMultiTenant"/> 实体写入 TenantId。</para>
/// </summary>
public interface ITenantContext
{
    /// <summary>当前请求所属租户 Id;未登录/匿名时为 null。</summary>
    string? CurrentTenantId { get; }

    /// <summary>是否已识别出当前租户。</summary>
    bool HasTenant => CurrentTenantId is not null;
}

/// <summary>基于 AsyncLocal 的当前租户上下文(线程/异步上下文内有效)。</summary>
public sealed class AsyncLocalTenantContext : ITenantContext
{
    private static readonly AsyncLocal<string?> _current = new();

    /// <inheritdoc/>
    public string? CurrentTenantId => _current.Value;

    /// <summary>设置当前租户(由中间件在请求开始时调用)。</summary>
    public void SetTenant(string? tenantId) => _current.Value = tenantId;
}
