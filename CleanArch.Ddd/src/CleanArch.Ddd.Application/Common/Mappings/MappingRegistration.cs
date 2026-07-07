using Mapster;
using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace CleanArch.Ddd.Application.Common.Mappings;

/// <summary>
/// Mapster 全局注册与映射配置发现。
/// 所有实现了 IRegister 的类会被自动扫描注册。
/// </summary>
public static class MappingRegistration
{
    public static IServiceCollection AddApplicationMappings(this IServiceCollection services, params Assembly[] assemblies)
    {
        var config = TypeAdapterConfig.GlobalSettings;
        config.Scan(assemblies.Length > 0
            ? assemblies
            : [Assembly.GetExecutingAssembly()]);

        services.AddSingleton(config);
        services.AddScoped<IMapper, ServiceMapper>();

        return services;
    }
}
