namespace DDDJNet.Domain.SeedWork;

/// <summary>
/// 智能枚举（Smart Enum / Enumeration）。比原生 <c>enum</c> 强大得多：
/// 可以携带行为、属性、甚至多态。DDD 中"状态机""类型码"首选它。
/// <para>
/// 例如 <c>OrderStatus</c> 可以有 <c>Pending</c>、<c>Paid</c>、<c>Shipped</c>，
/// 每个都能带自己的业务方法（如 <c>CanTransitionTo</c>），而原生 enum 做不到。
/// </para>
/// <para>用法：子类定义 <c>public static readonly OrderStatus Paid = new("Paid", 2);</c>，并通过 <see cref="FromValue"/> 反查。</para>
/// </summary>
/// <typeparam name="TEnum">子类枚举类型本身（CRTP 自引用）。</typeparam>
public abstract class Enumeration<TEnum> : IEquatable<Enumeration<TEnum>>
    where TEnum : Enumeration<TEnum>
{
    private static readonly Lazy<IReadOnlyDictionary<int, TEnum>> _byValue = new(
        () => GetAllFields().ToDictionary(e => e.Value));

    private static readonly Lazy<IReadOnlyDictionary<string, TEnum>> _byName = new(
        () => GetAllFields().ToDictionary(e => e.Name, StringComparer.OrdinalIgnoreCase));

    /// <summary>把子类里所有 public static 字段（即所有枚举项）捞出来。</summary>
    private static IEnumerable<TEnum> GetAllFields() =>
        typeof(TEnum)
            .GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)
            .Where(f => f.FieldType == typeof(TEnum))
            .Select(f => (TEnum)f.GetValue(null)!);

    /// <summary>枚举名，例如 "Paid"。</summary>
    public string Name { get; }

    /// <summary>枚举值，例如 2。</summary>
    public int Value { get; }

    protected Enumeration(string name, int value)
    {
        Name = name;
        Value = value;
    }

    /// <summary>根据数值反查枚举项。</summary>
    public static TEnum FromValue(int value) =>
        _byValue.Value.TryGetValue(value, out var item)
            ? item
            : throw new InvalidOperationException($"'{value}' 不是有效的 {typeof(TEnum).Name} 值。");

    /// <summary>根据名字反查枚举项（忽略大小写）。</summary>
    public static TEnum FromName(string name) =>
        _byName.Value.TryGetValue(name, out var item)
            ? item
            : throw new InvalidOperationException($"'{name}' 不是有效的 {typeof(TEnum).Name} 名称。");

    /// <summary>获取全部枚举项。</summary>
    public static IReadOnlyCollection<TEnum> List() => _byValue.Value.Values.ToList();

    public bool Equals(Enumeration<TEnum>? other)
    {
        if (other is null) return false;
        return GetType() == other.GetType() && Value == other.Value;
    }

    public override bool Equals(object? obj) => Equals(obj as Enumeration<TEnum>);
    public override int GetHashCode() => Value.GetHashCode();
    public override string ToString() => Name;

    public static bool operator ==(Enumeration<TEnum>? left, Enumeration<TEnum>? right) =>
        left?.Equals(right) ?? right is null;

    public static bool operator !=(Enumeration<TEnum>? left, Enumeration<TEnum>? right) =>
        !(left == right);
}
