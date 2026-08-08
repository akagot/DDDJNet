using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Memory;

namespace DDDJNet.Api.Common;

/// <summary>
/// 简易"按返回值缓存"过滤器(演示用)。生产环境建议替换为分布式缓存(Redis / Garnet)。
/// <para>
/// 用法:在 Minimal API 端点上挂 <c>.AddEndpointFilter&lt;CachedEndpointFilter&gt;()</c>。
/// 也可以基于方法签名 + 查询参数生成缓存键。</para>
/// </summary>
public sealed class CachedEndpointFilter(IMemoryCache cache) : IEndpointFilter
{
    private readonly IMemoryCache _cache = cache;
    private readonly TimeSpan _defaultTtl = TimeSpan.FromMinutes(5);

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var key = BuildKey(context);
        if (_cache.TryGetValue(key, out object? cached))
            return cached;

        var result = await next(context);
        if (result is not null)
            _cache.Set(key, result, _defaultTtl);
        return result;
    }

    private static string BuildKey(EndpointFilterInvocationContext context)
    {
        // 简化:用 HTTP 方法 + Path + Query 拼一个 key。
        var method = context.HttpContext.Request.Method;
        var path = context.HttpContext.Request.Path;
        var query = context.HttpContext.Request.QueryString;
        return $"cached:{method}:{path}{query}";
    }
}
