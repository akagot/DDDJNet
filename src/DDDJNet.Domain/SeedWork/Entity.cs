namespace DDDJNet.Domain.SeedWork;

/// <summary>
/// 实体基类。DDD 中"实体"=有唯一标识、标识相等即相等（而不是靠字段值）。
/// <para>
/// 例如两个 <c>Order</c> 即使所有字段都一样，只要 Id 不同就是两个订单；
/// 反之同一个订单改了名字，它还是它。这套相等性逻辑写在基类里，子类不用重复造轮子。
/// </para>
/// </summary>
/// <typeparam name="TId">主键类型（推荐用强类型 Id，比如 <c>OrderId</c> 而非裸 <c>Guid</c>）。</typeparam>
public abstract class Entity<TId> : IEquatable<Entity<TId>>
    where TId : notnull
{
    /// <summary>唯一标识。由子类通过受保护构造赋值，避免外部随意改 Id。</summary>
    public TId Id { get; protected set; } = default!;

    /// <summary>创建时间（UTC）。</summary>
    public DateTime CreatedOn { get; set; }

    /// <summary>最后更新时间（UTC）。</summary>
    public DateTime? UpdatedOn { get; set; }

    /// <summary>
    /// 实体相等性：先比引用，再比类型，最后比 Id。
    /// 注意——不比较字段值，这正是"实体"与"值对象"的核心区别。
    /// </summary>
    public bool Equals(Entity<TId>? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return GetType() == other.GetType() && EqualityComparer<TId>.Default.Equals(Id, other.Id);
    }

    public override bool Equals(object? obj) => Equals(obj as Entity<TId>);

    /// <summary>用 Id 做 HashCode，配合 Equals 保证一致性。</summary>
    public override int GetHashCode() => EqualityComparer<TId>.Default.GetHashCode(Id);

    public static bool operator ==(Entity<TId>? left, Entity<TId>? right) =>
        left?.Equals(right) ?? right is null;

    public static bool operator !=(Entity<TId>? left, Entity<TId>? right) => !(left == right);
}
