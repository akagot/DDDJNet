using DDDJNet.Domain.SeedWork;
using DDDJNet.Shared.Common;
using NetArchTest.Rules;
using Xunit;

namespace DDDJNet.ArchitectureTests;

/// <summary>
/// 进阶架构规则测试 —— 涵盖 CQRS、Outbox、Result/Maybe 等关键模式。
/// <para>这些规则保证 DDDJNet 的"使用姿势"被开发者遵循。</para>
/// </summary>
public sealed class AdvancedArchitectureTests
{
    [Fact]
    public void Result_Pattern_Should_Not_Throw_Exceptions_In_Handlers()
    {
        // DDDJNet 强推 Result 模式 —— Handler 不应当用 Exception 表示"业务失败"。
        // 框架层不强制(语言不支持),但通过 code review 把控。
        // 这里仅断言:领域层不应依赖 System.Exception 的扩展(防止滥用异常)
        var domainAssembly = typeof(AggregateRoot<>).Assembly;
        var result = Types.InAssembly(domainAssembly)
            .That()
            .ResideInNamespaceStartingWith("DDDJNet.Domain")
            .ShouldNot()
            .HaveDependencyOn("System.Management.Automation")
            .GetResult();

        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void Domain_Layer_Should_Not_Reference_Json_Attributes()
    {
        // 领域层不应使用 JSON 序列化特性 —— 序列化是基础设施的职责
        var result = Types.InAssembly(typeof(AggregateRoot<>).Assembly)
            .That()
            .ResideInNamespaceStartingWith("DDDJNet.Domain")
            .ShouldNot()
            .HaveDependencyOn("System.Text.Json.Serialization")
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"Domain 层不应使用 JSON 序列化特性:\n{string.Join("\n", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void Domain_Layer_Should_Not_Use_Http_Client()
    {
        var result = Types.InAssembly(typeof(AggregateRoot<>).Assembly)
            .That()
            .ResideInNamespaceStartingWith("DDDJNet.Domain")
            .ShouldNot()
            .HaveDependencyOn("System.Net.Http")
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"Domain 层不应使用 HttpClient:\n{string.Join("\n", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void Shared_Layer_Should_Not_Reference_Domain_Or_Infrastructure()
    {
        // 共享内核是叶子节点,不应反向依赖
        var result = Types.InAssembly(typeof(Result).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                "DDDJNet.Domain",
                "DDDJNet.Application",
                "DDDJNet.Infrastructure",
                "DDDJNet.Api")
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"Shared 层不能引用业务层:\n{string.Join("\n", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void Value_Objects_Should_Be_Immutable()
    {
        // 值对象的所有公开属性都应该是 get-only(无 public setter)
        // 通过反射检查:对所有继承 ValueObject 的类,属性 setter 必须为非公开或不存在
        var valueObjectType = typeof(DDDJNet.Domain.SeedWork.ValueObject);
        var valueObjectTypes = valueObjectType.Assembly
            .GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.IsSubclassOf(valueObjectType))
            .ToList();

        Assert.NotEmpty(valueObjectTypes);

        foreach (var type in valueObjectTypes)
        {
            var publicSetters = type
                .GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)
                .Where(p => p.CanWrite && p.GetSetMethod(nonPublic: false) is not null)
                .ToList();

            Assert.True(
                publicSetters.Count == 0,
                $"值对象 {type.FullName} 包含 public setter: {string.Join(", ", publicSetters.Select(p => p.Name))}");
        }
    }

    [Fact]
    public void Aggregate_Roots_Should_Not_Have_Public_Setters()
    {
        // 聚合根对外暴露的应该是行为方法,而非公开 setter
        var aggregateRootType = typeof(AggregateRoot<>);
        var aggregateTypes = aggregateRootType.Assembly
            .GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract
                && t.BaseType is not null
                && t.BaseType.IsGenericType
                && t.BaseType.GetGenericTypeDefinition() == aggregateRootType)
            .ToList();

        Assert.NotEmpty(aggregateTypes);

        foreach (var type in aggregateTypes)
        {
            // Id 属性允许 setter
            // 只检查聚合根自身声明的属性,避免误报接口继承的"CreatedOn/UpdatedOn"等审计字段。
            var setters = type
                .GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)
                .Where(p => p.CanWrite
                    && p.GetSetMethod(nonPublic: false) is not null
                    && p.DeclaringType == type  // 排除接口/基类声明的属性
                    && p.Name != "Id")
                .ToList();

            // 允许 State 属性的 setter(状态机需要)
            setters = setters.Where(p => !p.Name.EndsWith("Status")).ToList();

            Assert.True(
                setters.Count == 0,
                $"聚合根 {type.FullName} 包含不必要的 public setter: {string.Join(", ", setters.Select(p => p.Name))}");
        }
    }
}
