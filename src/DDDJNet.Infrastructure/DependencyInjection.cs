using DDDJNet.Application.Common.Interfaces;
using DDDJNet.Domain.Ordering;
using DDDJNet.Infrastructure.Common;
using DDDJNet.Infrastructure.Observability;
using DDDJNet.Infrastructure.Outbox;
using DDDJNet.Infrastructure.Persistence;
using DDDJNet.Infrastructure.Persistence.Interceptors;
using DDDJNet.Infrastructure.Persistence.Repositories;
using DDDJNet.Infrastructure.Resilience;
using DDDJNet.Shared.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Scrutor;

namespace DDDJNet.Infrastructure;

/// <summary>
/// Infrastructure 层依赖注入入口。把"数据库 + 仓储 + 拦截器 + 跨切服务"的注册收口在这里，
/// API 层只需一句 <c>services.AddInfrastructure(configuration)</c> 即可——延续 Furion 式极简注册理念。
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // 1. 时间提供者（生产环境读系统时钟；测试可替换为假实现）。
        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();

        // 2. HttpContext 访问器（供 CurrentUserService 使用）。
        services.AddHttpContextAccessor();
        services.AddSingleton<ICurrentUser, CurrentUserService>();

        // 3. 领域事件分发拦截器（进程内事件，MediatR 派发）。
        services.AddScoped<DomainEventDispatchInterceptor>();

        // 4. Outbox 拦截器（跨进程事件，先入 DB 再投递 MQ）。
        services.AddScoped<OutboxSaveChangesInterceptor>();

        // 5. EF Core + PostgreSQL，挂载两个拦截器。
        services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"));
            options.AddInterceptors(
                sp.GetRequiredService<DomainEventDispatchInterceptor>(),
                sp.GetRequiredService<OutboxSaveChangesInterceptor>());
        });

        // 6. 把 ApplicationDbContext 同时注册为 IApplicationDbContext 和 IUnitOfWork（同一实例，同一生命周期）。
        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());

        // 7. 仓储注册：扫描 Infrastructure 程序集，把所有仓储接口与实现自动配对。
        services.Scan(scan => scan
            .FromAssemblyOf<ApplicationDbContext>()
            .AddClasses(c => c.AssignableTo(typeof(Domain.SeedWork.IRepository<,>)))
            .UsingRegistrationStrategy(RegistrationStrategy.Skip) // 跳过已注册的，避免重复
            .AsMatchingInterface()
            .WithScopedLifetime());

        // 8. 跨切关注点：健康检查 + 弹性策略 + Outbox 后台分发。
        services.AddDDDJNetHealthChecks();
        services.AddDDDJNetResilience();

        services.AddSingleton<IIntegrationEventPublisher, LoggingIntegrationEventPublisher>();
        services.AddHostedService<OutboxProcessor>();

        return services;
    }
}
