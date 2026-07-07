using CleanArch.Ddd.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CleanArch.Ddd.Migrations;

/// <summary>
/// 设计时工厂：供 `dotnet ef migrations add` 等命令构造 AppDbContext。
/// 单独放在 Migrations 项目里，便于在 CI 中执行迁移脚本生成。
/// </summary>
public class MigrationsHostFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var config = new ConfigurationBuilder()
            .AddJsonFile("appsettings.Migrations.json", optional: true)
            .AddEnvironmentVariables()
            .AddCommandLine(args)
            .Build();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<AppDbContext>(options =>
        {
            var connectionString = config.GetConnectionString("Default")
                ?? "Host=localhost;Database=cleanarch;Username=postgres;Password=postgres";
            options.UseNpgsql(connectionString);
        });

        // AppDbContext 构造需要这些拦截器
        services.AddScoped<CleanArch.Ddd.Infrastructure.Persistence.Interceptors.AuditInterceptor>();
        services.AddScoped<CleanArch.Ddd.Infrastructure.Persistence.Interceptors.DomainEventInterceptor>();
        services.AddSingleton<CleanArch.Ddd.Domain.Abstractions.IDateTimeProvider, CleanArch.Ddd.Infrastructure.Services.SystemDateTimeProvider>();
        services.AddScoped<CleanArch.Ddd.Domain.Abstractions.ICurrentUser, CleanArch.Ddd.Infrastructure.Services.HttpContextCurrentUser>();
        services.AddHttpContextAccessor();
        services.AddScoped<CleanArch.Ddd.Domain.Abstractions.IDomainEventDispatcher, CleanArch.Ddd.Infrastructure.Services.MediatRDomainEventDispatcher>();

        var sp = services.BuildServiceProvider();
        return sp.GetRequiredService<AppDbContext>();
    }
}
