namespace DDDJNet.Domain.Ordering.Customers;

/// <summary>客户强类型 Id。详见 <see cref="Orders.OrderId"/> 的设计说明。</summary>
public readonly record struct CustomerId
{
    public Guid Value { get; }

    private CustomerId(Guid value) => Value = value;

    public static CustomerId New() => new(Guid.NewGuid());
    public static CustomerId From(Guid value) => new(value);

    public override string ToString() => Value.ToString();
}
