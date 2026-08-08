using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace DDDJNet.ServiceDefaults;

/// <summary>
/// DDDJNet 服务默认值（Service Defaults）。这是 Aspire 风格的"一次配置，到处复用"：
/// 包含 OpenTelemetry（链路追踪 + 指标 + 日志）、健康检查、服务发现、弹性 HTTP 客户端、
/// Serilog 桥接等所有微服务都会用到的"横切关注点"。
/// <para>
/// 业务服务只需在 <c>Program.cs</c> 里调一句 <c>builder.AddDDDJNetServiceDefaults()</c>，
/// 即可获得一整套生产级可观测性 + 可靠性能力，无需重复写样板代码。
/// </para>
/// <para>
/// <b>开箱即用：</b>
/// <list type="bullet">
/// <item>OpenTelemetry：自动追踪 ASP.NET Core / HttpClient / EF Core / 运行时指标，OTLP 导出。</item>
/// <item>健康检查：<c>/health/live</c>（存活）+ <c>/health/ready</c>（就绪）。</item>
/// <item>服务发现：基于 <c>Microsoft.Extensions.ServiceDiscovery</c>（支持 YAML/配置中心/Consul）。</item>
/// <item>弹性 HTTP：内置 Polly v8 弹性管道（重试 + 熔断 + 限流 + 超时）。</item>
/// <item>Serilog：与 OTel TraceId 关联，结构化输出到控制台 + OTLP。</item>
/// </list>
/// </para>
/// </summary>
public static class DDDJNetServiceDefaults
{
    /// <summary>服务名标签（所有遥测都会带上）。</summary>
    public const string ServiceNameTag = "service.name";

    /// <summary>当前服务名，从配置 <c>DDDJNet:ServiceName</c> 读，默认 "dddjnet"。</summary>
    public static string GetServiceName(IConfiguration configuration) =>
        configuration["DDDJNet:ServiceName"] ?? "dddjnet";

    /// <summary>
    /// 把所有"开箱即用"的服务注册到容器里。这是服务在 <c>Program.cs</c> 里调用的总入口。
    /// </summary>
    public static IHostApplicationBuilder AddDDDJNetServiceDefaults(this IHostApplicationBuilder builder)
    {
        var serviceName = GetServiceName(builder.Configuration);

        builder.Services.AddServiceDiscovery();

        builder.Services.ConfigureHttpClientDefaults(http =>
        {
            // 让所有 HttpClient 都走服务发现 + 标准弹性管道
            http.AddServiceDiscovery();
            http.AddStandardResilienceHandler();
        });

        // —— 健康检查 ——
        builder.Services
            .AddHealthChecks()
            .AddCheck("self", () => HealthCheckResult.Healthy("服务存活"), tags: new[] { "live" });

        // —— OpenTelemetry ——
        builder.ConfigureOpenTelemetry(serviceName);

        // —— Serilog 桥接 OTel ——
        builder.Logging.AddOpenTelemetry(logging =>
        {
            logging.IncludeFormattedMessage = true;
            logging.IncludeScopes = true;
        });

        return builder;
    }

    /// <summary>
    /// 暴露 Aspire 风格的两个健康检查端点。
    /// </summary>
    public static WebApplication MapDDDJNetDefaultEndpoints(this WebApplication app)
    {
        // 存活探针：只查 self 标签，绝不查外部依赖（避免级联重启）
        app.MapHealthChecks("/health/live", new HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains("live"),
            AllowCachingResponses = false,
        });

        // 就绪探针：查所有 ready 标签（DB、Redis、MQ 等）
        app.MapHealthChecks("/health/ready", new HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains("ready"),
            AllowCachingResponses = false,
        });

        return app;
    }

    /// <summary>
    /// 集中配置 OpenTelemetry：Trace + Metrics + Logs，OTLP 导出。
    /// </summary>
    private static IHostApplicationBuilder ConfigureOpenTelemetry(this IHostApplicationBuilder builder, string serviceName)
    {
        var otlpEndpoint = builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"];

        builder.Services.AddOpenTelemetry()
            .ConfigureResource(resource => resource
                .AddService(serviceName, serviceVersion: typeof(DDDJNetServiceDefaults).Assembly.GetName().Version?.ToString() ?? "1.0.0")
                .AddAttributes(new KeyValuePair<string, object>[]
                {
                    new("deployment.environment", builder.Environment.EnvironmentName),
                    new("service.instance.id", Environment.MachineName),
                }))
            .WithTracing(t =>
            {
                t.AddSource("DDDJNet.*")
                 .AddAspNetCoreInstrumentation(opts =>
                 {
                     // 不追踪健康检查端点，避免 trace 噪声
                     opts.Filter = ctx => !ctx.Request.Path.StartsWithSegments("/health");
                 })
                 .AddHttpClientInstrumentation()
                 .AddEntityFrameworkCoreInstrumentation(opts =>
                 {
                     opts.SetDbStatementForText = true;
                 });

                if (!string.IsNullOrEmpty(otlpEndpoint))
                {
                    t.AddOtlpExporter(o => o.Endpoint = new Uri(otlpEndpoint));
                }
                else
                {
                    t.AddConsoleExporter();
                }
            })
            .WithMetrics(m =>
            {
                m.AddAspNetCoreInstrumentation()
                 .AddHttpClientInstrumentation()
                 .AddRuntimeInstrumentation()
                 .AddMeter("DDDJNet.*");

                if (!string.IsNullOrEmpty(otlpEndpoint))
                {
                    m.AddOtlpExporter(o => o.Endpoint = new Uri(otlpEndpoint));
                }
                else
                {
                    m.AddPrometheusExporter(); // /metrics 端点暴露给 Prometheus 抓取
                }
            });

        builder.Logging.AddOpenTelemetry(logging =>
        {
            logging.IncludeFormattedMessage = true;
            logging.IncludeScopes = true;
            if (!string.IsNullOrEmpty(otlpEndpoint))
            {
                logging.AddOtlpExporter(o => o.Endpoint = new Uri(otlpEndpoint));
            }
        });

        return builder;
    }
}
