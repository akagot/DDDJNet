using DDDJNet.Domain.SeedWork;

namespace DDDJNet.Domain.Ordering.Products;

/// <summary>
/// SKU（库存单位）值对象。规范化为大写、固定长度格式，避免数据库里出现 "sku-1" 和 "SKU-1" 两条脏数据。
/// </summary>
public sealed class Sku : ValueObject
{
    /// <summary>SKU 字符串。</summary>
    public string Value { get; }

    private Sku(string value) => Value = value;

    /// <summary>工厂方法：校验格式（大写字母+数字+连字符，3~32 位）。</summary>
    public static Sku Create(string sku)
    {
        if (string.IsNullOrWhiteSpace(sku))
            throw new ArgumentException("SKU 不能为空。", nameof(sku));

        sku = sku.Trim().ToUpperInvariant();
        if (sku.Length is < 3 or > 32)
            throw new ArgumentException("SKU 长度必须在 3~32 之间。", nameof(sku));
        if (!sku.All(c => char.IsLetterOrDigit(c) || c == '-'))
            throw new ArgumentException("SKU 只能包含字母、数字和连字符。", nameof(sku));

        return new Sku(sku);
    }

    protected override IEnumerable<object?> GetEqualityComponents() { yield return Value; }

    public override string ToString() => Value;
}
