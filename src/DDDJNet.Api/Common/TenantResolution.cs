using DDDJNet.Domain.SeedWork;
using Microsoft.AspNetCore.Http;

namespace DDDJNet.Api.Common;

/// <summary>
/// 租户解析器:从 HTTP 请求中提取租户 ID。
/// <para>支持多种来源(按优先级):HTTP Header / JWT Claim / 子域名 / 查询参数。</para>
/// </summary>
public interface ITenantResolver
{
    /// <summary>从当前 <see cref="HttpContext"/> 中解析租户 ID;无法解析时返回 <c>null</c>。</summary>
    string? Resolve(HttpContext httpContext);
}

/// <summary>
/// 多租户解析策略枚举(位标志,可组合)。
/// </summary>
[Flags]
public enum TenantResolutionStrategy
{
    /// <summary>从 <c>X-Tenant-Id</c> HTTP Header 读取。</summary>
    Header = 1,
    /// <summary>从 JWT <c>tenant_id</c> Claim 读取。</summary>
    JwtClaim = 2,
    /// <summary>从子域名解析(如 <c>acme.api.dddjnet.com</c> → <c>acme</c>)。</summary>
    Subdomain = 4,
    /// <summary>从 <c>?tenant=acme</c> 查询参数读取(仅开发环境)。</summary>
    QueryString = 8,
    /// <summary>所有策略(默认值)。</summary>
    All = Header | JwtClaim | Subdomain | QueryString
}

/// <summary>
/// 默认的 <see cref="ITenantResolver"/> 实现:按 <see cref="TenantResolutionStrategy"/> 标志按位尝试。
/// </summary>
public sealed class HeaderTenantResolver : ITenantResolver
{
    public const string TenantHeaderName = "X-Tenant-Id";
    public const string TenantClaim = "tenant_id";
    public const string TenantQueryName = "tenant";

    private readonly TenantResolutionStrategy _strategies;

    public HeaderTenantResolver(TenantResolutionStrategy strategies = TenantResolutionStrategy.All)
    {
        _strategies = strategies;
    }

    public string? Resolve(HttpContext httpContext)
    {
        // 1) HTTP Header
        if ((_strategies & TenantResolutionStrategy.Header) != 0
            && httpContext.Request.Headers.TryGetValue(TenantHeaderName, out var hv)
            && !string.IsNullOrWhiteSpace(hv))
        {
            return hv.ToString().Trim();
        }

        // 2) JWT Claim
        if ((_strategies & TenantResolutionStrategy.JwtClaim) != 0
            && httpContext.User?.Identity?.IsAuthenticated == true)
        {
            var claim = httpContext.User.FindFirst(TenantClaim)?.Value;
            if (!string.IsNullOrWhiteSpace(claim))
                return claim;
        }

        // 3) Subdomain (e.g. acme.api.dddjnet.com → acme)
        if ((_strategies & TenantResolutionStrategy.Subdomain) != 0)
        {
            var host = httpContext.Request.Host.Host;
            var sub = ExtractSubdomain(host);
            if (!string.IsNullOrWhiteSpace(sub))
                return sub;
        }

        // 4) Query String (only dev)
        if ((_strategies & TenantResolutionStrategy.QueryString) != 0
            && httpContext.Request.Query.TryGetValue(TenantQueryName, out var qv)
            && !string.IsNullOrWhiteSpace(qv))
        {
            return qv.ToString().Trim();
        }

        return null;
    }

    private static string? ExtractSubdomain(string host)
    {
        if (string.IsNullOrEmpty(host) || host == "localhost") return null;
        var parts = host.Split('.', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length >= 3 ? parts[0] : null;
    }
}

/// <summary>
/// 租户解析中间件:在请求进入时从 <see cref="ITenantResolver"/> 解析租户 ID,
/// 设置到 <see cref="ITenantContext"/>,并暴露给后续的 EF Core 全局过滤器。
/// </summary>
public sealed class TenantResolutionMiddleware
{
    private readonly RequestDelegate _next;

    public TenantResolutionMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(
        HttpContext context,
        ITenantResolver resolver,
        ITenantContext tenantContext)
    {
        var tenantId = resolver.Resolve(context);
        if (!string.IsNullOrWhiteSpace(tenantId))
        {
            if (tenantContext is AsyncLocalTenantContext als)
            {
                als.SetTenant(tenantId);
            }
            // 把租户 ID 注入到 Trace,方便链路追踪
            context.TraceIdentifier = $"{context.TraceIdentifier}|t={tenantId}";
        }
        await _next(context);
    }
}

/// <summary>
/// <see cref="TenantResolutionMiddleware"/> 的扩展方法。
/// </summary>
public static class TenantResolutionMiddlewareExtensions
{
    public static IApplicationBuilder UseDDDJNetTenantResolution(this IApplicationBuilder app)
        => app.UseMiddleware<TenantResolutionMiddleware>();
}
