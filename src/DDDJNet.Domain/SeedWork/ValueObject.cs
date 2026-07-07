namespace DDDJNet.Domain.SeedWork;

/// <summary>
/// 值对象基类。值对象（Value Object）=没有唯一标识、靠"所有字段值"判定相等、且应被当作不可变。
/// <para>
/// 例如 <c>Money(金额, 币种)</c>、<c>Address(省, 市, 街道)</c>、<c>Email</c>。
/// 两个 <c>Money(10, CNY)</c> 就是相等的，谁是谁无所谓——这就是值对象。
/// </para>
/// <para>
/// 子类只需实现 <see cref="GetEqualityComponents"/>，把参与相等的字段吐出来即可。
/// </para>
/// </summary>
public abstract class ValueObject
{
    /// <summary>返回参与相等性比较的所有字段。</summary>
    protected abstract IEnumerable<object?> GetEqualityComponents();

    public override bool Equals(object? obj)
    {
        if (obj is null || obj.GetType() != GetType()) return false;
        var other = (ValueObject)obj;
        return GetEqualityComponents().SequenceEqual(other.GetEqualityComponents());
    }

    public override int GetHashCode() =>
        GetEqualityComponents()
            .Aggregate(0, (hash, obj) => HashCode.Combine(hash, obj?.GetHashCode() ?? 0));

    public static bool operator ==(ValueObject? left, ValueObject? right) =>
        left?.Equals(right) ?? right is null;

    public static bool operator !=(ValueObject? left, ValueObject? right) => !(left == right);
}
