using DDDJNet.Domain.SeedWork;
using DDDJNet.Shared.Common;

namespace DDDJNet.Domain.Ordering.Customers;

/// <summary>
/// 客户聚合根。展示值对象（Email/Address）如何嵌入聚合根、以及简单的不变量守护。
/// </summary>
public class Customer : AggregateRoot<CustomerId>, IAuditableEntity
{
    /// <summary>姓名。</summary>
    public string Name { get; private set; } = default!;

    /// <summary>邮箱（值对象，天然保证合法）。</summary>
    public Email Email { get; private set; } = default!;

    /// <summary>收货地址（值对象）。</summary>
    public Address? ShippingAddress { get; private set; }

    protected Customer() { }

    /// <summary>工厂方法：注册新客户。</summary>
    public static Result<Customer> Create(string name, Email email, Address? shippingAddress = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Error.Validation("customer.empty_name", "客户姓名不能为空。");

        var customer = new Customer
        {
            Id = CustomerId.New(),
            Name = name.Trim(),
            Email = email,
            ShippingAddress = shippingAddress,
        };
        return customer;
    }

    /// <summary>更新收货地址。</summary>
    public void UpdateShippingAddress(Address address)
    {
        ShippingAddress = address;
        UpdatedOn = DateTime.UtcNow;
    }

    /// <summary>改名。</summary>
    public Result Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            return Error.Validation("customer.empty_name", "客户姓名不能为空。");
        Name = newName.Trim();
        UpdatedOn = DateTime.UtcNow;
        return Result.Success();
    }
}
