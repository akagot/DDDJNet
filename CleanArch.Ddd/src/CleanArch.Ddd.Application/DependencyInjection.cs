using CleanArch.Ddd.Application.Common.Behaviors;
using CleanArch.Ddd.Application.Common.Mappings;
using FluentValidation;
using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace CleanArch.Ddd.Application;

/// <summary>
/// 应用层 DI 注册入口。供 Web/Hosting 层调用一次即可。
/// 这里集中装配：MediatR、FluentValidation、Mapster、Pipeline Behaviors。
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        // MediatR
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);
            cfg.AddOpenBehavior(typeof(UnhandledExceptionBehavior<,>));
            cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
            cfg.AddOpenBehavior(typeof(PerformanceBehavior<,>));
        });

        // FluentValidation
        services.AddValidatorsFromAssembly(assembly);

        // Mapster
        services.AddApplicationMappings(assembly);

        // 领域服务
        services.AddScoped<Domain.Products.Services.ProductPricingService>();

        return services;
    }
}
