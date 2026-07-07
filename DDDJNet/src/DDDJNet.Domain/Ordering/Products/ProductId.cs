namespace DDDJNet.Domain.Ordering.Products;

/// <summary>产品强类型 Id。详见 <see cref="Orders.OrderId"/> 的设计说明。</summary>
public readonly record struct ProductId
{
    public Guid Value { get; }

    private ProductId(Guid value) => Value = value;

    public static ProductId New() => new(Guid.NewGuid());
    public static ProductId From(Guid value) => new(value);

    public override string ToString() => Value.ToString();
}
