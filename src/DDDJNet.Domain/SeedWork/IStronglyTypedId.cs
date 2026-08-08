using System.Collections.Concurrent;
using System.Reflection;

namespace DDDJNet.Domain.SeedWork;

/// <summary>
/// 强类型 Id 抽象基类。比起裸 <c>Guid</c> / <c>int</c>，强类型 Id 的最大价值是
/// <b>把"语义"嵌进类型系统</b>：让 <c>OrderId</c> 和 <c>CustomerId</c> 在编译期就互不兼容。
/// <para>
/// 子类只需一行：
/// <code>
/// public readonly record struct OrderId(Guid Value) : IStronglyTypedId&lt;OrderId&gt;
/// {
///     public static OrderId New() =&gt; new(UuidV7.NewGuid());
///     public static OrderId Empty =&gt; new(Guid.Empty);
/// }
/// </code>
/// </para>
/// <para>
/// 设计灵感来自 Vladimir Khorikov / Ardalis，融合了 <c>record struct</c> 的值语义与
/// 显式 <c>New()</c> 工厂方法的"显式优于隐式"哲学。</para>
/// </summary>
public interface IStronglyTypedId<TSelf> where TSelf : IStronglyTypedId<TSelf>
{
    /// <summary>底层值（Guid / int / string…）。</summary>
    object Value { get; }
}

/// <summary>
/// 强类型 Id 工厂注册表 —— 把"如何生成一个 Guid"这件事从类型里抽出来。
/// <para>
/// 默认用 <c>Guid.CreateVersion7()</c>（.NET 9+ 内置）。如果你想换成 Snowflake / ULID / 自增 Id，
/// 只需实现 <see cref="IIdFactory{TId}"/> 然后注册一次即可，业务代码一行不用动。</para>
/// </summary>
public static class StronglyTypedId
{
    private static readonly ConcurrentDictionary<Type, object> _factories = new();

    /// <summary>为指定 Id 类型注册一个工厂。</summary>
    public static void RegisterFactory<TId>(IIdFactory<TId> factory) where TId : struct
    {
        ArgumentNullException.ThrowIfNull(factory);
        _factories[typeof(TId)] = factory;
    }

    /// <summary>生成一个指定类型的新 Id（优先使用注册的工厂，否则用 Guid V7）。</summary>
    public static TId NewId<TId>() where TId : struct
    {
        if (_factories.TryGetValue(typeof(TId), out var f) && f is IIdFactory<TId> typed)
            return typed.New();

        // 默认:用 Guid V7 + 反射调构造函数(支持 private ctor / record struct / record class)
        var guid = UuidV7.NewGuid();
        return CreateFromGuid<TId>(guid);
    }

    /// <summary>从 Guid 构造 Id(支持 private 构造函数 / record struct / record class)。</summary>
    public static TId FromGuid<TId>(Guid value) where TId : struct
    {
        if (_factories.TryGetValue(typeof(TId), out var f) && f is IIdFactory<TId> typed)
            return typed.New();
        return CreateFromGuid<TId>(value);
    }

    private static TId CreateFromGuid<TId>(Guid value) where TId : struct
    {
        var type = typeof(TId);
        // 优先匹配 public/internal/private 的 Guid 构造函数(record struct 主构造也命中)
        var ctor = type.GetConstructor(
            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance,
            binder: null,
            types: [typeof(Guid)],
            modifiers: null);

        if (ctor is null)
            throw new InvalidOperationException(
                $"类型 {type.FullName} 必须有一个接收 Guid 的构造函数(public 或 internal)。");

        return (TId)ctor.Invoke([value]);
    }

    /// <summary>清除所有工厂（主要用于测试隔离）。</summary>
    public static void ResetFactories() => _factories.Clear();
}

/// <summary>Id 工厂抽象。用于扩展自定义 Id 生成策略（雪花、ULID、雪花算法等）。</summary>
public interface IIdFactory<TId> where TId : struct
{
    TId New();
}

/// <summary>
/// UUID v7 工具类 —— .NET 9+ 推荐用 <c>Guid.CreateVersion7()</c>，
/// 因为它<b>时间有序</b>，能避免 B-Tree 索引页分裂，写入吞吐比 v4 高数倍。
/// <para>
/// UUID v7 = 48 位毫秒级 Unix 时间戳 + 12 位随机数（保证同一毫秒内的唯一性）+ 6 位版本/变体。
/// 因此你可以从 Guid 里反解出创建时间，<see cref="ExtractTimestamp"/>。</para>
/// </summary>
public static class UuidV7
{
    /// <summary>生成一个新的 UUID v7（时间有序）。</summary>
    public static Guid NewGuid() => Guid.CreateVersion7();

    /// <summary>从 UUID v7 中反解出毫秒级 Unix 时间戳。</summary>
    /// <returns>UTC 时间；如果不是 v7 则返回 null。</returns>
    public static DateTimeOffset? ExtractTimestamp(Guid guid)
    {
        // 仅 v7 支持时间戳提取
        if (guid.Version != 7) return null;
        // 读取前 6 字节（48 位）作为 big-endian 毫秒时间戳
        var bytes = guid.ToByteArray(bigEndian: true);
        var ms = ((long)bytes[0] << 40) | ((long)bytes[1] << 32) |
                 ((long)bytes[2] << 24) | ((long)bytes[3] << 16) |
                 ((long)bytes[4] << 8)  | bytes[5];
        return DateTimeOffset.FromUnixTimeMilliseconds(ms);
    }
}

