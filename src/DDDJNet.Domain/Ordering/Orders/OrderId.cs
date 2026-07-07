namespace DDDJNet.Domain.Ordering.Orders;

/// <summary>
/// 订单强类型 Id。比起裸 <c>Guid</c>，强类型 Id 能在编译期就防住"把 customerId 当 orderId 传"的低级错误，
/// 也能让 IDE 自动补全更精准。这是现代 DDD/.NET 实践的标配。
/// <para>
/// 用法：<c>OrderId.New()</c> 生成新 Id；<c>OrderId.From(guid)</c> 从已有值构造。
/// </para>
/// </summary>
public readonly record struct OrderId
{
    public Guid Value { get; }

    private OrderId(Guid value) => Value = value;

    /// <summary>生成一个新的随机订单 Id。</summary>
    public static OrderId New() => new(Guid.NewGuid());

    /// <summary>从已有 <see cref="Guid"/> 构造。</summary>
    public static OrderId From(Guid value) => new(value);

    public override string ToString() => Value.ToString();
}
