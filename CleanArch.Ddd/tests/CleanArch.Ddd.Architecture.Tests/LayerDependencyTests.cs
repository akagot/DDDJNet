using ArchUnitNET.Domain;
using ArchUnitNET.Loader;
using ArchUnitNET.xUnitExtensions;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace CleanArch.Ddd.Architecture.Tests;

/// <summary>
/// 架构守护测试：确保 DDD 分层依赖不被破坏。
/// 任何破坏依赖方向的提交都会让这些测试失败。
/// </summary>
public class LayerDependencyTests
{
    private static readonly Architecture Architecture = new ArchLoader()
        .LoadAssemblies(
            typeof(Domain.SeedWork.Entity).Assembly,
            typeof(Application.DependencyInjection).Assembly,
            typeof(Infrastructure.DependencyInjection).Assembly,
            typeof(Web.Api.Program).Assembly)
        .Build();

    private static readonly IObjectProvider<IType> DomainLayer =
        Types().That().ResideInNamespace("CleanArch.Ddd.Domain", true).As("Domain 层");

    private static readonly IObjectProvider<IType> ApplicationLayer =
        Types().That().ResideInNamespace("CleanArch.Ddd.Application", true).As("Application 层");

    private static readonly IObjectProvider<IType> InfrastructureLayer =
        Types().That().ResideInNamespace("CleanArch.Ddd.Infrastructure", true).As("Infrastructure 层");

    private static readonly IObjectProvider<IType> WebLayer =
        Types().That().ResideInNamespace("CleanArch.Ddd.Web.Api", true).As("Web.Api 层");

    [Fact]
    public void Domain_ShouldNotDependOnApplicationOrInfrastructureOrWeb()
    {
        var rule = Types().That().Are(DomainLayer)
            .Should().NotDependOnAny(ApplicationLayer)
            .AndShould().NotDependOnAny(InfrastructureLayer)
            .AndShould().NotDependOnAny(WebLayer);

        rule.Check(Architecture);
    }

    [Fact]
    public void Application_ShouldNotDependOnInfrastructureOrWeb()
    {
        var rule = Types().That().Are(ApplicationLayer)
            .Should().NotDependOnAny(InfrastructureLayer)
            .AndShould().NotDependOnAny(WebLayer);

        rule.Check(Architecture);
    }

    [Fact]
    public void Infrastructure_ShouldNotDependOnWeb()
    {
        Types().That().Are(InfrastructureLayer)
            .Should().NotDependOnAny(WebLayer)
            .Check(Architecture);
    }
}
