using System.Reflection;
using DDDJNet.Application.Common.Behaviors;
using FluentValidation;
using Mapster;
using MapsterMapper;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace DDDJNet.Application;

/// <summary>
/// Application 层依赖注入入口。把"组装应用层服务"这件事收口在这里，
/// API 层只需调一句 <c>services.AddApplication()</c> 即可，不用关心细节——这正是 Furion 式"极简注册"的思路。
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        // 1. MediatR：自动扫描本程序集注册所有 IRequest/IRequestHandler。
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));

        // 2. FluentValidation：自动注册所有 AbstractValidator。
        services.AddValidatorsFromAssembly(assembly);

        // 3. MediatR 管道行为：注册顺序很重要——先异常兜底，再日志，最后校验。
        //    执行顺序是"后注册先执行"（像洋葱皮），所以校验最先跑、日志次之。
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(UnhandledExceptionBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        // 4. Mapster：扫描所有 IMapFrom<> 实现，集中注册映射配置。
        var typeAdapterConfig = TypeAdapterConfig.GlobalSettings;
        typeAdapterConfig.Scan(assembly);
        services.AddSingleton(typeAdapterConfig);
        services.AddScoped<IMapper, ServiceMapper>();

        return services;
    }
}
