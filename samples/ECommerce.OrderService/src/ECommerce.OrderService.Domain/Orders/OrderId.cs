using DDDJNet.Domain.SeedWork;
using DDDJNet.Shared.Common;

namespace DDDJNet.Sample.OrderService.Domain.Orders;

/// <summary>
/// 强类型订单 Id(基于 UUID v7, 自带时间有序性)。
/// <para>业务上,任何"Id"都不应该是裸 Guid —— 强类型能在编译期就防止"误把 UserId 当 OrderId 传"。</para>
/// </summary>
public readonly partial record struct OrderId(Guid Value) : IStronglyTypedId<OrderId>
{
    public static OrderId New() => new(UuidV7.NewGuid());
    public static OrderId Empty => default;

    public override string ToString() => Value.ToString();
    public static implicit operator Guid(OrderId id) => id.Value;
    public static explicit operator OrderId(Guid value) => new(value);
}
