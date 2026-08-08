using System.Diagnostics;
using DDDJNet.Infrastructure.Observability;
using Microsoft.Extensions.DependencyInjection;
using Polly;
using Polly.CircuitBreaker;
using Polly.Retry;
using Polly.Timeout;

namespace DDDJNet.Infrastructure.Resilience;

/// <summary>
/// DDDJNet 弹性（Resilience）扩展。提供与 OpenTelemetry 自动埋点集成良好的 ResiliencePipeline：
/// <list type="bullet">
/// <item>指数退避重试（带 jitter 抖动）</item>
/// <item>熔断器（断路保护下游）</item>
/// <item>整体超时（避免雪崩）</item>
/// </list>
/// <para>
/// 设计灵感：Microsoft.Extensions.Http.Resilience 的 <c>AddStandardResilienceHandler()</c>，
/// 但更轻量、无需 HttpClient 上下文，方便在 Domain/Application 层直接使用。
/// </para>
/// </summary>
public static class DDDJNetResilienceExtensions
{
    public static IServiceCollection AddDDDJNetResilience(this IServiceCollection services)
    {
        // 注册一个默认的 ResiliencePipeline，Handler 里注入即可。
        services.AddResiliencePipeline("dddjnet-default", builder =>
        {
            builder
                .AddRetry(new RetryStrategyOptions
                {
                    ShouldHandle = new PredicateBuilder().Handle<Exception>(ex => ex is not OperationCanceledException),
                    MaxRetryAttempts = 3,
                    BackoffType = DelayBackoffType.Exponential,
                    UseJitter = true,
                    Delay = TimeSpan.FromMilliseconds(200),
                    OnRetry = args =>
                    {
                        Activity.Current?.AddEvent(new ActivityEvent("dddjnet.retry",
                            tags: new ActivityTagsCollection
                            {
                                { "attempt", args.AttemptNumber },
                                { "exception", args.Outcome.Exception?.GetType().Name },
                            }));
                        return ValueTask.CompletedTask;
                    },
                })
                .AddCircuitBreaker(new CircuitBreakerStrategyOptions
                {
                    ShouldHandle = new PredicateBuilder().Handle<Exception>(),
                    FailureRatio = 0.5,
                    SamplingDuration = TimeSpan.FromSeconds(30),
                    MinimumThroughput = 5,
                    BreakDuration = TimeSpan.FromSeconds(15),
                })
                .AddTimeout(TimeSpan.FromSeconds(5));
        });

        return services;
    }
}
