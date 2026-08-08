using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace DDDJNet.Api.Common;

/// <summary>
/// DDDJNet 限流策略(基于 .NET 7+ 内置的 <c>System.Threading.RateLimiting</c>)。
/// <para>
/// 默认提供三档:
/// <list type="bullet">
/// <item><b>Global</b>:全局令牌桶,每用户 100 req/s。</item>
/// <item><b>Anonymous</b>:匿名用户更严格,每 IP 20 req/s。</item>
/// <item><b>Write</b>:写接口(POST/PUT/DELETE)限流,防止误用与压垮下游。</item>
/// </list>
/// </para>
/// </summary>
public static class RateLimitingExtensions
{
    public const string GlobalPolicyName = "global";
    public const string AnonymousPolicyName = "anonymous";
    public const string WritePolicyName = "write";

    public static IServiceCollection AddDDDJNetRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            // 全局限流:按用户 / IP 分桶
            options.AddPolicy(GlobalPolicyName, httpContext =>
            {
                var key = httpContext.User.Identity?.Name
                    ?? httpContext.Connection.RemoteIpAddress?.ToString()
                    ?? "anonymous";
                return RateLimitPartition.GetTokenBucketLimiter(key, _ => new TokenBucketRateLimiterOptions
                {
                    TokenLimit = 100,
                    ReplenishmentPeriod = TimeSpan.FromSeconds(1),
                    TokensPerPeriod = 100,
                    QueueLimit = 10,
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                });
            });

            // 匿名更严
            options.AddPolicy(AnonymousPolicyName, httpContext =>
            {
                if (httpContext.User.Identity?.IsAuthenticated == true)
                    return RateLimitPartition.GetNoLimiter("authed");

                var key = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                return RateLimitPartition.GetFixedWindowLimiter(key, _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 20,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0,
                });
            });

            // 写接口:固定窗口 60 req/min
            options.AddPolicy(WritePolicyName, httpContext =>
            {
                var key = httpContext.User.Identity?.Name
                    ?? httpContext.Connection.RemoteIpAddress?.ToString()
                    ?? "anonymous";
                return RateLimitPartition.GetFixedWindowLimiter(key, _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 60,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0,
                });
            });

            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = async (context, ct) =>
            {
                context.HttpContext.Response.Headers["Retry-After"] = "60";
                await context.HttpContext.Response.WriteAsync("Too many requests. Please retry later.", ct);
            };
        });

        return services;
    }
}
