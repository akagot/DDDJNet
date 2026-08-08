using DDDJNet.Domain.Ordering.Customers;
using DDDJNet.Domain.Ordering.Orders;
using DDDJNet.Domain.SeedWork;

namespace DDDJNet.Tests;

/// <summary>
/// 强类型 Id 与 UUIDv7 工具的单元测试。
/// 这些测试覆盖了"框架如何为聚合根生成可排序、可追溯的标识符"这一基础能力。
/// </summary>
public class StronglyTypedIdTests
{
    [Fact]
    public void UuidV7_生成的Guid版本应为7()
    {
        var id = UuidV7.NewGuid();

        // RFC 9562 §5.7: v7 = 时间戳 + 随机
        Assert.Equal(7, id.Version);
    }

    [Fact]
    public void UuidV7_应能反解出时间戳()
    {
        var before = DateTimeOffset.UtcNow.AddMilliseconds(-50);
        var id = UuidV7.NewGuid();
        var after = DateTimeOffset.UtcNow.AddMilliseconds(50);

        var ts = UuidV7.ExtractTimestamp(id);

        Assert.NotNull(ts);
        Assert.True(ts.Value >= before, $"Expected {ts.Value} >= {before}");
        Assert.True(ts.Value <= after, $"Expected {ts.Value} <= {after}");
    }

    [Fact]
    public void UuidV7_批量生成应时间递增()
    {
        // 间隔 5ms 生成多个 Guid,验证时间戳部分整体递增(不严格有序,但应非递减)
        var ids = new List<Guid>();
        for (int i = 0; i < 5; i++)
        {
            ids.Add(UuidV7.NewGuid());
            Thread.Sleep(2);
        }

        var timestamps = ids
            .Select(UuidV7.ExtractTimestamp)
            .Where(x => x.HasValue)
            .Select(x => x!.Value)
            .ToList();

        // 序列应非递减
        for (int i = 1; i < timestamps.Count; i++)
            Assert.True(timestamps[i] >= timestamps[i - 1],
                $"Expected {timestamps[i]} >= {timestamps[i - 1]}");
    }

    [Fact]
    public void ExtractTimestamp_v4Guid应返回null()
    {
        // Guid.NewGuid() 默认是 v4
        var v4 = Guid.NewGuid();
        Assert.Null(UuidV7.ExtractTimestamp(v4));
    }

    [Fact]
    public void StronglyTypedId_NewId_应返回非空值()
    {
        var orderId = StronglyTypedId.NewId<OrderId>();
        var customerId = StronglyTypedId.NewId<CustomerId>();

        Assert.NotEqual(Guid.Empty, orderId.Value);
        Assert.NotEqual(Guid.Empty, customerId.Value);
        Assert.NotEqual(orderId.Value, customerId.Value);
    }

    [Fact]
    public void StronglyTypedId_注册的工厂应被使用()
    {
        try
        {
            // 注册一个返回固定 Guid 的工厂
            var fixedGuid = Guid.Parse("12345678-1234-1234-1234-123456789abc");
            StronglyTypedId.RegisterFactory<OrderId>(new FixedIdFactory<OrderId>(fixedGuid));

            var id = StronglyTypedId.NewId<OrderId>();
            Assert.Equal(fixedGuid, id.Value);
        }
        finally
        {
            StronglyTypedId.ResetFactories();
        }
    }

    [Fact]
    public void StronglyTypedId_ResetFactories后应回到默认实现()
    {
        // 先注册一个会抛异常的工厂
        StronglyTypedId.RegisterFactory<OrderId>(new ThrowingIdFactory<OrderId>());

        try
        {
            Assert.Throws<InvalidOperationException>(() => StronglyTypedId.NewId<OrderId>());
        }
        finally
        {
            StronglyTypedId.ResetFactories();
        }

        // 重置后,默认 UUIDv7 应工作
        var id = StronglyTypedId.NewId<OrderId>();
        Assert.NotEqual(Guid.Empty, id.Value);
        Assert.Equal(7, id.Value.Version);
    }

    [Fact]
    public void StronglyTypedId_注册null应抛异常()
    {
        Assert.Throws<ArgumentNullException>(() =>
            StronglyTypedId.RegisterFactory<OrderId>(null!));
    }
}

/// <summary>测试用:返回固定值的 Id 工厂。</summary>
file sealed class FixedIdFactory<TId>(Guid value) : IIdFactory<TId> where TId : struct
{
    public TId New()
    {
        // 使用反射 + NonPublic 标志,避免对私有构造函数调用失败（Activator 默认只找 public ctor）。
        var ctor = typeof(TId).GetConstructor(
            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance,
            binder: null,
            types: [typeof(Guid)],
            modifiers: null)
            ?? throw new InvalidOperationException($"类型 {typeof(TId).FullName} 必须有一个接收 Guid 的构造函数。");
        return (TId)ctor.Invoke([value]);
    }
}

/// <summary>测试用:总是抛异常的 Id 工厂,用于验证错误传播。</summary>
file sealed class ThrowingIdFactory<TId> : IIdFactory<TId> where TId : struct
{
    public TId New() => throw new InvalidOperationException("test factory failure");
}
