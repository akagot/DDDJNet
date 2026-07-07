using CleanArch.Ddd.Domain.Abstractions;
using CleanArch.Ddd.Domain.Products;
using CleanArch.Ddd.Domain.Repositories;
using CleanArch.Ddd.Infrastructure.Authentication;
using CleanArch.Ddd.Infrastructure.Persistence;
using CleanArch.Ddd.Infrastructure.Persistence.Interceptors;
using CleanArch.Ddd.Infrastructure.Persistence.Repositories;
using CleanArch.Ddd.Infrastructure.Persistence.Seeding;
using CleanArch.Ddd.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CleanArch.Ddd.Infrastructure;

/// <summary>
/// 基础设施层 DI 注册入口。
/// 集中注册：DbContext、仓储、工作单元、拦截器、领域服务实现、JWT、Identity 等。
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // 时间提供器
        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();

        // HTTP 上下文访问器
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, HttpContextCurrentUser>();
        services.AddScoped<ICurrentUserSetter, CurrentUserSetter>();

        // 领域事件派发器
        services.AddScoped<IDomainEventDispatcher, MediatRDomainEventDispatcher>();

        // EF Core DbContext
        services.AddDbContext<AppDbContext>((sp, options) =>
        {
            var connectionString = configuration.GetConnectionString("Default")
                ?? throw new InvalidOperationException("未配置连接字符串 Default");

            var provider = configuration.GetValue<string>("Database:Provider") ?? "postgresql";

            if (string.Equals(provider, "sqlite", StringComparison.OrdinalIgnoreCase))
            {
                options.UseSqlite(connectionString);
            }
            else
            {
                options.UseNpgsql(connectionString, npgsql =>
                {
                    // 迁移放在独立的 Migrations 项目里，避免基础设施层与迁移文件耦合
                    npgsql.MigrationsAssembly("CleanArch.Ddd.Migrations");
                    npgsql.EnableRetryOnFailure();
                });
            }
        });

        // 拦截器
        services.AddScoped<AuditInterceptor>();
        services.AddScoped<DomainEventInterceptor>();

        // 仓储与工作单元
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IUnitOfWork, EfUnitOfWork>();

        // 数据库初始化器
        services.AddScoped<DatabaseInitializer>();

        // JWT
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.AddSingleton<JwtTokenService>();

        // 健康检查
        services.AddHealthChecks()
            .AddDbContextCheck<AppDbContext>(name: "database", tags: ["db", "ready"]);

        return services;
    }
}
