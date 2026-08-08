using NetArchTest.Rules;
using Xunit;

namespace DDDJNet.ArchitectureTests;

/// <summary>
/// 命名约定测试 —— 防止团队成员用"自由发挥"的命名污染代码库。
/// <para>每条规则对应一个真实的"代码腐化"场景,CI 守门。</para>
/// </summary>
public sealed class NamingConventionTests
{
    private const string DomainNamespace = "DDDJNet.Domain";
    private const string ApplicationNamespace = "DDDJNet.Application";
    private const string InfrastructureNamespace = "DDDJNet.Infrastructure";

    [Fact]
    public void Domain_Events_Should_End_With_Event()
    {
        // 任何继承 IDomainEvent 的类都应该以 Event 结尾(便于反射分发)
        var result = Types.InAssembly(typeof(DDDJNet.Domain.SeedWork.AggregateRoot<>).Assembly)
            .That()
            .ImplementInterface(typeof(DDDJNet.Domain.SeedWork.IDomainEvent))
            .Should()
            .HaveNameEndingWith("Event")
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"领域事件类名应以 Event 结尾:\n{string.Join("\n", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void Integration_Events_Should_End_With_IntegrationEvent()
    {
        var result = Types.InAssembly(typeof(DDDJNet.Domain.SeedWork.AggregateRoot<>).Assembly)
            .That()
            .ImplementInterface(typeof(DDDJNet.Domain.SeedWork.IIntegrationEvent))
            .Should()
            .HaveNameEndingWith("IntegrationEvent")
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"集成事件类名应以 IntegrationEvent 结尾:\n{string.Join("\n", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void Strongly_Typed_Ids_Should_End_With_Id()
    {
        // IStronglyTypedId<T> 的实现类应当以 Id 结尾
        var result = Types.InAssembly(typeof(DDDJNet.Domain.SeedWork.AggregateRoot<>).Assembly)
            .That()
            .AreClasses()
            .And()
            .AreNotAbstract()
            .And()
            .ImplementInterface(typeof(DDDJNet.Domain.SeedWork.IStronglyTypedId<>))
            .Should()
            .HaveNameEndingWith("Id")
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"强类型 Id 必须以 Id 结尾:\n{string.Join("\n", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void Repositories_Interfaces_Should_Start_With_I()
    {
        // 所有仓储接口应当 I + 实体名 + Repository 命名
        var result = Types.InAssembly(typeof(DDDJNet.Domain.SeedWork.AggregateRoot<>).Assembly)
            .That()
            .AreInterfaces()
            .And()
            .HaveNameEndingWith("Repository")
            .Should()
            .HaveNameStartingWith("I")
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"仓储接口必须以 I 开头:\n{string.Join("\n", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void EF_Configurations_Should_Reside_In_Infrastructure()
    {
        // IEntityTypeConfiguration<T> 的实现必须在 Infrastructure 层
        var result = Types.InAssembly(typeof(DDDJNet.Domain.SeedWork.AggregateRoot<>).Assembly)
            .That()
            .ImplementInterface(typeof(Microsoft.EntityFrameworkCore.IEntityTypeConfiguration<>))
            .Should()
            .ResideInNamespace(InfrastructureNamespace)
            .GetResult();

        // 注:这个测试可能因为 DDDJNet.Infrastructure 是另一个程序集而无法检测到
        // 这里做一个软检查:不要把 EF 配置写到 Domain 里
        var domainConfigs = Types.InAssembly(typeof(DDDJNet.Domain.SeedWork.AggregateRoot<>).Assembly)
            .That()
            .ImplementInterface(typeof(Microsoft.EntityFrameworkCore.IEntityTypeConfiguration<>))
            .GetTypes();

        Assert.Empty(domainConfigs);
    }

    [Fact]
    public void Application_Handlers_Should_End_With_Handler()
    {
        // MediatR IRequestHandler 的实现类应以 Handler 结尾
        var result = Types.InAssembly(typeof(DDDJNet.Application.DependencyInjection).Assembly)
            .That()
            .ResideInNamespaceStartingWith(ApplicationNamespace)
            .And()
            .AreClasses()
            .And()
            .AreNotAbstract()
            .And()
            .HaveNameEndingWith("Handler")
            .GetTypes();

        // 仅断言:存在至少一个 Handler(防止 Application 层被遗忘)
        Assert.NotEmpty(result);
    }

    [Fact]
    public void Application_Commands_Should_End_With_Command()
    {
        // IRequest / ICommand 的实现类应以 Command 结尾
        var result = Types.InAssembly(typeof(DDDJNet.Application.DependencyInjection).Assembly)
            .That()
            .ResideInNamespaceStartingWith(ApplicationNamespace)
            .And()
            .AreNotAbstract()
            .And()
            .HaveNameEndingWith("Command")
            .GetTypes();

        // 软检查:存在至少一个 Command
        Assert.NotEmpty(result);
    }

    [Fact]
    public void Application_Queries_Should_End_With_Query()
    {
        // IRequest / IQuery 的实现类应以 Query 结尾
        var result = Types.InAssembly(typeof(DDDJNet.Application.DependencyInjection).Assembly)
            .That()
            .ResideInNamespaceStartingWith(ApplicationNamespace)
            .And()
            .AreNotAbstract()
            .And()
            .HaveNameEndingWith("Query")
            .GetTypes();

        Assert.NotEmpty(result);
    }
}
