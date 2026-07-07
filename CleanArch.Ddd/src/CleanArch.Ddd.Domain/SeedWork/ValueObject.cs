namespace CleanArch.Ddd.Domain.SeedWork;

/// <summary>
/// 值对象基类。无标识，按所有字段值进行相等比较，应为不可变。
/// </summary>
public abstract class ValueObject
{
    /// <summary>
    /// 返回参与相等比较的原子值集合。
    /// </summary>
    protected abstract IEnumerable<object?> GetEqualityComponents();

    public override bool Equals(object? obj)
    {
        if (obj is null || obj.GetType() != GetType())
        {
            return false;
        }

        var other = (ValueObject)obj;
        return GetEqualityComponents().SequenceEqual(other.GetEqualityComponents());
    }

    public override int GetHashCode()
    {
        return GetEqualityComponents()
            .Aggregate(0, (hash, obj) =>
            {
                unchecked
                {
                    return (hash * 31) + (obj?.GetHashCode() ?? 0);
                }
            });
    }

    public static bool operator ==(ValueObject? a, ValueObject? b) =>
        a is null ? b is null : a.Equals(b);

    public static bool operator !=(ValueObject? a, ValueObject? b) => !(a == b);
}
