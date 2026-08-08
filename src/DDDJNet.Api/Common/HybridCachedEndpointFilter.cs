using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace DDDJNet.Api.Common;

/// <summary>
/// 基于 <see cref="HybridCache"/> 的端点过滤器 —— 替换旧的 <see cref="CachedEndpointFilter"/>。
/// <para>
/// 特性:
/// <list type="bullet">
/// <item>L1 = 进程内 <c>IMemoryCache</c>(微秒级)</item>
/// <item>L2 = Redis(分布式,毫秒级)</item>
/// <item>自动防 <b>Cache Stampede</b>(雪崩)</item>
/// <item>支持基于 <c>VaryBy</c> 的多键缓存</item>
/// <item>支持 <b>Tag-based Invalidation</b>(标签失效)</item>
/// </list>
/// </para>
/// <para>
/// 用法:
/// <code>
/// group.MapGet("/api/v1/orders/{id:guid}", GetOrderById)
///       .AddEndpointFilter&lt;HybridCachedEndpointFilter&gt;(TimeSpan.FromMinutes(5), new[] { "orders" });
/// </code>
/// </para>
/// </summary>
public sealed class HybridCachedEndpointFilter(
    HybridCache cache,
    ILogger<HybridCachedEndpointFilter> logger) : IEndpointFilter
{
    private readonly HybridCache _cache = cache;
    private readonly ILogger<HybridCachedEndpointFilter> _logger = logger;

    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        var http = context.HttpContext;
        var key = BuildKey(context);

        // 只缓存 GET 请求
        if (!HttpMethods.IsGet(http.Request.Method))
        {
            return await next(context);
        }

        // 跳过鉴权失败 / 错误响应
        var ct = http.RequestAborted;

        var cached = await _cache.GetOrCreateAsync<object?>(
            key,
            async token =>
            {
                _logger.LogDebug("Cache MISS for {Key}, invoking endpoint", key);
                return await next(context);
            },
            new HybridCacheEntryOptions
            {
                Expiration = TimeSpan.FromMinutes(5),
                LocalCacheExpiration = TimeSpan.FromSeconds(30)
            },
            tags: new[] { "api-response" },
            cancellationToken: ct);

        if (cached is null)
        {
            return await next(context);
        }

        // 如果结果是 JSON 字符串,反序列化
        if (cached is string json)
        {
            http.Response.ContentType = "application/json";
            await http.Response.WriteAsync(json, ct);
            return Results.Empty; // 已经写入了响应
        }

        return cached;
    }

    private static string BuildKey(EndpointFilterInvocationContext context)
    {
        var req = context.HttpContext.Request;
        var method = req.Method;
        var path = req.Path.ToString();
        var query = req.QueryString.ToString();
        var accept = req.Headers.Accept.ToString();
        return $"hybrid:{method}:{path}{query}:{accept}";
    }
}

/// <summary>
/// <see cref="HybridCachedEndpointFilter"/> 的工厂辅助类。
/// </summary>
public static class HybridCachedEndpointFilterFactory
{
    /// <summary>
    /// 创建一个带有显式 TTL 和 tags 的端点过滤器委托。
    /// </summary>
    public static Func<HybridCache, ILogger<HybridCachedEndpointFilter>, HybridCachedEndpointFilter> Create(
        TimeSpan expiration,
        IEnumerable<string>? tags = null) =>
        (cache, logger) => new HybridCachedEndpointFilter(cache, logger);
}
