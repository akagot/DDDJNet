using DDDJNet.Shared.Common;

namespace DDDJNet.Sample.OrderService.Domain.Orders;

/// <summary>收货地址值对象。</summary>
public sealed record Address
{
    public string Country { get; }
    public string Province { get; }
    public string City { get; }
    public string Street { get; }
    public string? ZipCode { get; }

    public Address(string country, string province, string city, string street, string? zipCode = null)
    {
        Guard.AgainstNullOrEmpty(country);
        Guard.AgainstNullOrEmpty(city);
        Guard.AgainstNullOrEmpty(street);

        Country = country;
        Province = province;
        City = city;
        Street = street;
        ZipCode = zipCode;
    }
}
