using System.Reflection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace DDDJNet.Api.Common;

/// <summary>
/// DDDJNet 自研的"端点模块化"抽象 —— 借鉴 Carter 的设计但更轻量,
/// 不引入第三方依赖。
/// <para>
/// 用法:实现 <see cref="IEndpointModule"/> 接口,把端点注册逻辑放到 <see cref="MapEndpoints"/>
/// 方法里,框架启动时通过 <see cref="EndpointModuleExtensions.MapDDDJNetModules"/>
/// 一行代码自动发现并注册所有模块。</para>
/// </summary>
public interface IEndpointModule
{
    /// <summary>
    /// 此模块的 OpenAPI Tag 名称,用于在 Scalar/Swagger 中分组展示。
    /// </summary>
    string Tag { get; }

    /// <summary>
    /// 此模块的命名前缀,用于端点命名前缀(可选)。
    /// </summary>
    string? RoutePrefix => null;

    /// <summary>
    /// 注册所有端点到 <see cref="IEndpointRouteBuilder"/>。
    /// </summary>
    void MapEndpoints(IEndpointRouteBuilder endpoints);
}

/// <summary>
/// 自动发现程序集内所有 <see cref="IEndpointModule"/> 实现并注册。
/// </summary>
public static class EndpointModuleExtensions
{
    /// <summary>
    /// 扫描当前应用域内所有 <see cref="IEndpointModule"/> 实现,统一调用 <see cref="IEndpointModule.MapEndpoints"/>。
    /// </summary>
    public static IEndpointRouteBuilder MapDDDJNetModules(this IEndpointRouteBuilder builder)
    {
        var modules = DiscoverModules();
        foreach (var module in modules)
        {
            module.MapEndpoints(builder);
        }
        return builder;
    }

    /// <summary>
    /// 从入口程序集扫描所有 <see cref="IEndpointModule"/> 实现类。
    /// </summary>
    public static IEnumerable<IEndpointModule> DiscoverModules()
    {
        var entryAssembly = Assembly.GetEntryAssembly() ?? typeof(IEndpointModule).Assembly;
        return entryAssembly
            .GetTypes()
            .Where(t => !t.IsAbstract && !t.IsInterface
                && typeof(IEndpointModule).IsAssignableFrom(t))
            .Select(Activator.CreateInstance)
            .Cast<IEndpointModule>()
            .OrderBy(m => m.Tag);
    }
}
