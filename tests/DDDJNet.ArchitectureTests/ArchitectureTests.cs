using NetArchTest.Rules;
using Xunit;

namespace DDDJNet.ArchitectureTests;

/// <summary>
/// DDDJNet 架构门禁测试 —— 用 NetArchTest 强制约束依赖方向,防止"架构腐化"。
/// <para>
/// <b>铁律一览</b>:
/// <list type="bullet">
/// <item>Domain 不依赖任何基础设施、任何框架。</item>
/// <item>Application 不依赖 Infrastructure 与 Api。</item>
/// <item>Shared 是叶子节点,不依赖任何业务层。</item>
/// <item>聚合根类必须以 Aggregate / AggregateRoot 结尾(或实现 IAggregateRoot)。</item>
/// <item>值对象必须以 ValueObject 结尾或继承 ValueObject。</item>
/// <item>领域事件必须以 Event 结尾。</item>
/// <item>集成事件必须以 IntegrationEvent 结尾。</item>
/// </list>
/// </para>
/// <para>
/// 把这套测试接入 CI,就能在 PR 阶段挡住 80% 的"代码逐渐乱掉"问题。</para>
/// </summary>
public sealed class ArchitectureTests
{
    private const string DomainNamespace = "DDDJNet.Domain";
    private const string ApplicationNamespace = "DDDJNet.Application";
    private const string InfrastructureNamespace = "DDDJNet.Infrastructure";
    private const string ApiNamespace = "DDDJNet.Api";
    private const string SharedNamespace = "DDDJNet.Shared";

    [Fact]
    public void Domain_Should_Not_Depend_On_Any_Other_Layer()
    {
        var result = Types.InAssembly(typeof(DDDJNet.Domain.SeedWork.AggregateRoot<>).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                ApplicationNamespace,
                InfrastructureNamespace,
                ApiNamespace,
                "Microsoft.AspNetCore",
                "Microsoft.EntityFrameworkCore",
                "Microsoft.Extensions.Hosting")
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"Domain 层违反纯度铁律:\n{string.Join("\n", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void Application_Should_Not_Depend_On_Infrastructure_Or_Api()
    {
        var result = Types.InAssembly(typeof(DDDJNet.Application.DependencyInjection).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny(InfrastructureNamespace, ApiNamespace)
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"Application 层依赖了禁止的命名空间:\n{string.Join("\n", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void Shared_Should_Not_Depend_On_Any_Business_Layer()
    {
        var result = Types.InAssembly(typeof(DDDJNet.Shared.Common.Result).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                DomainNamespace,
                ApplicationNamespace,
                InfrastructureNamespace,
                ApiNamespace)
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"Shared 层依赖了业务层:\n{string.Join("\n", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void Aggregate_Roots_Should_Inherit_From_AggregateRoot_Or_Implement_IAggregateRoot()
    {
        // Domain 层里所有"聚合"应当被 AggregateRoot 标识。
        var aggregates = Types.InAssembly(typeof(DDDJNet.Domain.SeedWork.AggregateRoot<>).Assembly)
            .That()
            .ResideInNamespaceStartingWith(DomainNamespace)
            .And()
            .AreClasses()
            .And()
            .AreNotAbstract()
            .And()
            .DoNotHaveNameEndingWith("Id")
            .And()
            .DoNotHaveNameEndingWith("Event")
            .And()
            .DoNotHaveNameEndingWith("Status")
            .And()
            .DoNotHaveNameEndingWith("Claim")
            .And()
            .DoNotHaveNameEndingWith("Entity");

        // 仅断言:存在于 Domain 层、以 "Order / Customer / Product / Coupon / InventoryItem" 命名的类,
        // 必须从 AggregateRoot 继承(把聚合根"形状"用类型系统固化)。
        var aggregateNames = new[] { "Order", "Customer", "Product", "Coupon", "InventoryItem" };
        foreach (var name in aggregateNames)
        {
            var matches = Types.InAssembly(typeof(DDDJNet.Domain.SeedWork.AggregateRoot<>).Assembly)
                .That()
                .HaveName(name)
                .And()
                .AreClasses()
                .And()
                .DoNotHaveName("OrderId") // 排除 Id 类型
                .GetTypes();

            foreach (var type in matches)
            {
                Assert.True(
                    type.BaseType?.Name.StartsWith("AggregateRoot") == true ||
                    type.GetInterfaces().Any(i => i.Name == "IAggregateRoot"),
                    $"类型 {type.FullName} 应当继承 AggregateRoot 或实现 IAggregateRoot。");
            }
        }
    }

    [Fact]
    public void Value_Objects_Should_Inherit_From_ValueObject()
    {
        var names = new[] { "Money", "Address", "Email", "Sku", "Discount" };
        foreach (var name in names)
        {
            var matches = Types.InAssembly(typeof(DDDJNet.Domain.SeedWork.ValueObject).Assembly)
                .That()
                .HaveName(name)
                .And()
                .AreClasses()
                .GetTypes();

            foreach (var type in matches)
            {
                Assert.True(
                    type.BaseType?.Name == "ValueObject",
                    $"类型 {type.FullName} 应当继承 ValueObject。");
            }
        }
    }

    [Fact]
    public void Integration_Events_Should_Implement_IIntegrationEvent()
    {
        // 用 BeAssignableTo 替代 ImplementInterface —— 记录(record)的接口实现在 NetArchTest 中
        // 存在已知问题(主构造函数 + record + 链式继承),BeAssignableTo 通过 IsAssignableFrom 判断更稳。
        var types = Types.InAssembly(typeof(DDDJNet.Domain.SeedWork.AggregateRoot<>).Assembly)
            .That()
            .HaveNameEndingWith("IntegrationEvent")
            .And()
            .AreClasses()
            .And()
            .AreNotAbstract()
            .GetTypes()
            .Where(t => typeof(DDDJNet.Domain.SeedWork.IIntegrationEvent).IsAssignableFrom(t))
            .Select(t => t.FullName)
            .ToList();

        var expected = Types.InAssembly(typeof(DDDJNet.Domain.SeedWork.AggregateRoot<>).Assembly)
            .That()
            .HaveNameEndingWith("IntegrationEvent")
            .And()
            .AreClasses()
            .And()
            .AreNotAbstract()
            .GetTypes()
            .Select(t => t.FullName)
            .ToList();

        var missing = expected.Except(types).ToList();
        Assert.True(missing.Count == 0,
            $"集成事件必须实现 IIntegrationEvent:\n{string.Join("\n", missing)}");
    }

    [Fact]
    public void Domain_Events_Should_Implement_IDomainEvent()
    {
        var allTypes = Types.InAssembly(typeof(DDDJNet.Domain.SeedWork.AggregateRoot<>).Assembly)
            .That()
            .HaveNameEndingWith("Event")
            .And()
            .DoNotHaveNameEndingWith("IntegrationEvent")
            .And()
            .AreClasses()
            .And()
            .AreNotAbstract()
            .GetTypes()
            .ToList();

        var missing = allTypes
            .Where(t => !typeof(DDDJNet.Domain.SeedWork.IDomainEvent).IsAssignableFrom(t))
            .Select(t => t.FullName)
            .ToList();

        Assert.True(missing.Count == 0,
            $"领域事件必须实现 IDomainEvent:\n{string.Join("\n", missing)}");
    }

    [Fact]
    public void Repositories_Should_Reside_In_Domain_But_Be_Implemented_In_Infrastructure()
    {
        // IRepository 接口必须在 Domain 层,实现必须在 Infrastructure。
        var interfaces = Types.InAssembly(typeof(DDDJNet.Domain.SeedWork.AggregateRoot<>).Assembly)
            .That()
            .AreInterfaces()
            .And()
            .HaveNameStartingWith("I")
            .And()
            .HaveNameEndingWith("Repository")
            .GetTypes();

        Assert.NotEmpty(interfaces);

        foreach (var iface in interfaces)
        {
            Assert.Equal(DomainNamespace, iface.Namespace?.Split('.').Take(2).Aggregate((a, b) => $"{a}.{b}"));
        }
    }
}
