using DDDJNet.Domain.SeedWork;

namespace DDDJNet.Domain.Ordering.Customers;

/// <summary>
/// 地址值对象。省/市/街道/邮编构成一个整体，整体相等才相等。
/// 地址没有唯一标识（"北京朝阳区"不会因为换了个 Id 就变成另一个地方），所以是值对象。
/// </summary>
public sealed class Address : ValueObject
{
    public string Province { get; }
    public string City { get; }
    public string Street { get; }
    public string? ZipCode { get; }

    private Address(string province, string city, string street, string? zipCode)
    {
        Province = province;
        City = city;
        Street = street;
        ZipCode = zipCode;
    }

    /// <summary>工厂方法：校验必填项后创建。</summary>
    public static Address Create(string province, string city, string street, string? zipCode = null)
    {
        if (string.IsNullOrWhiteSpace(province)) throw new ArgumentException("省份不能为空。", nameof(province));
        if (string.IsNullOrWhiteSpace(city)) throw new ArgumentException("城市不能为空。", nameof(city));
        if (string.IsNullOrWhiteSpace(street)) throw new ArgumentException("街道不能为空。", nameof(street));

        return new Address(
            province.Trim(),
            city.Trim(),
            street.Trim(),
            string.IsNullOrWhiteSpace(zipCode) ? null : zipCode.Trim());
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Province;
        yield return City;
        yield return Street;
        yield return ZipCode;
    }

    public override string ToString() => $"{Province}{City}{Street}{(ZipCode is null ? "" : $" ({ZipCode})")}";
}
