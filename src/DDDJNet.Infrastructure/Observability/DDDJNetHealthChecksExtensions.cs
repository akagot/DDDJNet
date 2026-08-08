using DDDJNet.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace DDDJNet.Infrastructure.Observability;

/// <summary>
/// DDDJNet 健康检查扩展。一次性注册所有组件探针：
/// <list type="bullet">
/// <item>数据库（EF Core DbContext 连接）</item>
/// <item>自身进程（self）</item>
/// <item>可扩展：Redis / RabbitMQ / 外部 API 等</item>
/// </list>
/// <para>
/// 推荐挂载路径：<c>/health/live</c>（进程存活）+ <c>/health/ready</c>（依赖就绪），
/// 这样 K8s 才能正确路由流量。
/// </para>
/// </summary>
public static class DDDJNetHealthChecksExtensions
{
    public static IServiceCollection AddDDDJNetHealthChecks(this IServiceCollection services)
    {
        services.AddHealthChecks()
            .AddCheck("self", () => HealthCheckResult.Healthy("DDDJNet 服务存活"), tags: new[] { "live" })
            .AddDbContextCheck<ApplicationDbContext>("db", tags: new[] { "ready", "db" });

        return services;
    }
}
