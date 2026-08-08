using DDDJNet.Domain.Ordering.Customers;
using DDDJNet.Domain.Ordering.Orders;
using DDDJNet.Domain.Ordering.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace DDDJNet.Infrastructure.Persistence.Configurations;

/// <summary>
/// 强类型 Id 与 <see cref="Guid"/> 之间的值转换辅助方法。
/// 强类型 Id 都是 <c>readonly record struct</c>，EF Core 不认识，需要告诉它怎么存取。
/// </summary>
internal static partial class StronglyTypedIdConverters
{
    public static ValueConverter<OrderId, Guid> OrderIdConverter { get; } =
        new(v => v.Value, v => OrderId.From(v));

    public static ValueConverter<OrderItemId, Guid> OrderItemIdConverter { get; } =
        new(v => v.Value, v => OrderItemId.From(v));

    public static ValueConverter<ProductId, Guid> ProductIdConverter { get; } =
        new(v => v.Value, v => ProductId.From(v));

    public static ValueConverter<CustomerId, Guid> CustomerIdConverter { get; } =
        new(v => v.Value, v => CustomerId.From(v));
}

/// <summary>
/// 订单聚合根映射。展示强类型 Id 转换、智能枚举存储、值对象（Money）作为复杂属性。
/// </summary>
internal sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("orders");
        builder.HasKey(o => o.Id);

        // 强类型 Id → Guid 列
        builder.Property(o => o.Id)
            .HasConversion(StronglyTypedIdConverters.OrderIdConverter)
            .HasColumnName("id");

        builder.Property(o => o.CustomerId)
            .HasConversion(StronglyTypedIdConverters.CustomerIdConverter)
            .HasColumnName("customer_id");

        // 智能枚举 OrderStatus → 存为 int（即 OrderStatus.Value）
        builder.Property(o => o.Status)
            .HasConversion(s => s.Value, v => Domain.Ordering.Orders.OrderStatus.FromValue(v))
            .HasColumnName("status");

        builder.Property(o => o.Currency).HasColumnName("currency").HasMaxLength(3);
        builder.Property(o => o.Remark).HasColumnName("remark").HasMaxLength(500);
        builder.Property(o => o.PlacedOn).HasColumnName("placed_on");
        builder.Property(o => o.CreatedOn).HasColumnName("created_on");
        builder.Property(o => o.UpdatedOn).HasColumnName("updated_on");

        // 私有字段集合映射：EF Core 可以映射到 backing field。
        var itemsMetadata = builder.Metadata.FindNavigation(nameof(Order.Items));
        builder.HasMany(o => o.Items)
            .WithOne()
            .HasForeignKey(i => i.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Ignore(o => o.TotalAmount); // 计算属性，不持久化
    }
}

/// <summary>订单明细行映射。</summary>
internal sealed class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("order_items");
        builder.HasKey(i => i.Id);

        builder.Property(i => i.Id)
            .HasConversion(StronglyTypedIdConverters.OrderItemIdConverter)
            .HasColumnName("id");

        builder.Property(i => i.OrderId)
            .HasConversion(StronglyTypedIdConverters.OrderIdConverter)
            .HasColumnName("order_id");

        builder.Property(i => i.ProductId)
            .HasConversion(StronglyTypedIdConverters.ProductIdConverter)
            .HasColumnName("product_id");

        builder.Property(i => i.ProductName).HasColumnName("product_name").HasMaxLength(200);
        builder.Property(i => i.Quantity).HasColumnName("quantity");

        // Money 作为复杂属性（EF Core 8+ 支持，存为 unit_price_amount + unit_price_currency 两列）
        builder.ComplexProperty(i => i.UnitPrice, cp =>
        {
            cp.Property(m => m.Amount).HasColumnName("unit_price_amount").HasPrecision(18, 2);
            cp.Property(m => m.Currency).HasColumnName("unit_price_currency").HasMaxLength(3);
        });

        builder.Ignore(i => i.SubTotal); // 计算属性
    }
}

/// <summary>商品聚合根映射。</summary>
internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .HasConversion(StronglyTypedIdConverters.ProductIdConverter)
            .HasColumnName("id");

        builder.Property(p => p.Name).HasColumnName("name").HasMaxLength(200);

        // SKU 值对象 → 存为字符串
        builder.Property(p => p.Sku)
            .HasConversion(s => s.Value, v => Domain.Ordering.Products.Sku.Create(v))
            .HasColumnName("sku").HasMaxLength(32);

        // Price 作为复杂属性
        builder.ComplexProperty(p => p.Price, cp =>
        {
            cp.Property(m => m.Amount).HasColumnName("price_amount").HasPrecision(18, 2);
            cp.Property(m => m.Currency).HasColumnName("price_currency").HasMaxLength(3);
        });

        builder.Property(p => p.Stock).HasColumnName("stock");
        builder.Property(p => p.IsActive).HasColumnName("is_active");
        builder.Property(p => p.CreatedOn).HasColumnName("created_on");
        builder.Property(p => p.UpdatedOn).HasColumnName("updated_on");

        builder.HasIndex(p => p.Sku).IsUnique();
    }
}

/// <summary>客户聚合根映射。</summary>
internal sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("customers");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasConversion(StronglyTypedIdConverters.CustomerIdConverter)
            .HasColumnName("id");

        builder.Property(c => c.Name).HasColumnName("name").HasMaxLength(100);

        // Email 值对象 → 存为字符串
        builder.Property(c => c.Email)
            .HasConversion(e => e.Value, v => Domain.Ordering.Customers.Email.Create(v))
            .HasColumnName("email").HasMaxLength(256);

        // Address 作为可选的拥有类型（nullable owned entity）
        builder.OwnsOne(c => c.ShippingAddress, sa =>
        {
            sa.Property(a => a.Province).HasColumnName("ship_province").HasMaxLength(50);
            sa.Property(a => a.City).HasColumnName("ship_city").HasMaxLength(50);
            sa.Property(a => a.Street).HasColumnName("ship_street").HasMaxLength(200);
            sa.Property(a => a.ZipCode).HasColumnName("ship_zipcode").HasMaxLength(20);
        });

        builder.Property(c => c.CreatedOn).HasColumnName("created_on");
        builder.Property(c => c.UpdatedOn).HasColumnName("updated_on");

        builder.HasIndex(c => c.Email).IsUnique();
    }
}
