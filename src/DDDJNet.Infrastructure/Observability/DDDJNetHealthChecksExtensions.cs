using DDDJNet.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DDDJNet.Infrastructure.Observability;

/// <summary>
/// DDDJNet 健康检查扩展 —— 业务依赖探针（数据库 / Redis / RabbitMQ 等）。
/// <para>
/// <b>注意</b>：<c>"self"</c> 进程存活探针由 <c>DDDJNet.ServiceDefaults</c> 统一注册，避免重复。
/// </para>
/// <para>
/// 推荐挂载路径：<c>/health/live</c>（进程存活）+ <c>/health/ready</c>（依赖就绪），
/// 这样 K8s 才能正确路由流量。</para>
/// </summary>
public static class DDDJNetHealthChecksExtensions
{
    public static IServiceCollection AddDDDJNetHealthChecks(this IServiceCollection services)
    {
        services.AddHealthChecks()
            .AddDbContextCheck<ApplicationDbContext>("db", tags: new[] { "ready", "db" });

        return services;
    }
}
