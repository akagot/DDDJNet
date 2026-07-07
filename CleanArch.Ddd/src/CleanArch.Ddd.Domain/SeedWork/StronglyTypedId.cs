namespace CleanArch.Ddd.Domain.SeedWork;

/// <summary>
/// 强类型标识基类，作为 ValueObject 实现。
/// 强类型 Id 可在编译期避免不同聚合 Id 混用，是 DDD 最佳实践之一。
/// </summary>
/// <typeparam name="TKey">底层主键类型，通常为 Guid / long / string。</typeparam>
public abstract class StronglyTypedId<TKey> : ValueObject, IComparable<StronglyTypedId<TKey>>
    where TKey : IComparable<TKey>
{
    public TKey Value { get; }

    protected StronglyTypedId(TKey value)
    {
        Value = value;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public int CompareTo(StronglyTypedId<TKey>? other)
    {
        return other is null ? 1 : Value.CompareTo(other.Value);
    }

    public override string ToString() => Value?.ToString() ?? string.Empty;

    public static implicit operator TKey(StronglyTypedId<TKey> id) => id.Value;
}
