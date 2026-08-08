using DDDJNet.Domain.Coupons;
using DDDJNet.Domain.Inventory.Items;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace DDDJNet.Infrastructure.Persistence.Configurations;

/// <summary>优惠券上下文相关 Id 转换器。</summary>
internal static partial class StronglyTypedIdConverters
{
    public static ValueConverter<InventoryItemId, Guid> InventoryItemIdConverter { get; } =
        new(v => v.Value, v => InventoryItemId.From(v));

    public static ValueConverter<CouponId, Guid> CouponIdConverter { get; } =
        new(v => v.Value, v => CouponId.From(v));

    public static ValueConverter<CouponClaimId, Guid> CouponClaimIdConverter { get; } =
        new(v => v.Value, v => CouponClaimId.From(v));
}

/// <summary>库存项聚合根映射。</summary>
internal sealed class InventoryItemConfiguration : IEntityTypeConfiguration<InventoryItem>
{
    public void Configure(EntityTypeBuilder<InventoryItem> builder)
    {
        builder.ToTable("inventory_items");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasConversion(StronglyTypedIdConverters.InventoryItemIdConverter)
            .HasColumnName("id");

        builder.Property(x => x.ProductId).HasColumnName("product_id");
        builder.Property(x => x.Sku).HasColumnName("sku").HasMaxLength(64).IsRequired();
        builder.Property(x => x.Warehouse).HasColumnName("warehouse").HasMaxLength(32).IsRequired();
        builder.Property(x => x.OnHand).HasColumnName("on_hand");
        builder.Property(x => x.Reserved).HasColumnName("reserved");
        builder.Property(x => x.LowStockThreshold).HasColumnName("low_stock_threshold");
        builder.Property(x => x.CreatedOn).HasColumnName("created_on");
        builder.Property(x => x.UpdatedOn).HasColumnName("updated_on");

        // 计算属性 → 不入库
        builder.Ignore(x => x.Available);
        builder.Ignore(x => x.IsLowStock);

        // StockMovement 作为内部 owned entity（聚合内实体）。
        builder.OwnsMany(x => x.Movements, mb =>
        {
            mb.ToTable("inventory_item_movements");
            mb.WithOwner().HasForeignKey("inventory_item_id");
            mb.HasKey(m => m.Id);
            mb.Property(m => m.Id).HasColumnName("id").ValueGeneratedOnAdd();
            mb.Property(m => m.Type).HasColumnName("type").HasConversion<int>();
            mb.Property(m => m.Quantity).HasColumnName("quantity");
            mb.Property(m => m.Reason).HasColumnName("reason").HasMaxLength(500);
            mb.Property(m => m.Reference).HasColumnName("reference").HasMaxLength(128);
            mb.Property(m => m.OccurredOn).HasColumnName("occurred_on");
        });

        builder.HasIndex(x => new { x.ProductId, x.Warehouse });
        builder.HasIndex(x => new { x.Sku, x.Warehouse }).IsUnique();
    }
}

/// <summary>优惠券聚合根映射。</summary>
internal sealed class CouponConfiguration : IEntityTypeConfiguration<Coupon>
{
    public void Configure(EntityTypeBuilder<Coupon> builder)
    {
        builder.ToTable("coupons");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasConversion(StronglyTypedIdConverters.CouponIdConverter)
            .HasColumnName("id");

        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
        builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(64).IsRequired();
        builder.Property(x => x.TotalQuantity).HasColumnName("total_quantity");
        builder.Property(x => x.ClaimedQuantity).HasColumnName("claimed_quantity");
        builder.Property(x => x.UsedQuantity).HasColumnName("used_quantity");
        builder.Property(x => x.PerUserLimit).HasColumnName("per_user_limit");
        builder.Property(x => x.ValidFrom).HasColumnName("valid_from");
        builder.Property(x => x.ValidUntil).HasColumnName("valid_until");

        builder.Property(x => x.Status)
            .HasConversion(s => s.Value, v => CouponStatus.FromValue(v))
            .HasColumnName("status");

        builder.Property(x => x.CreatedOn).HasColumnName("created_on");
        builder.Property(x => x.UpdatedOn).HasColumnName("updated_on");

        // Discount 值对象 → 复杂属性（EF Core 8+ 强大特性）
        builder.ComplexProperty(x => x.Discount, cp =>
        {
            cp.Property(d => d.Type).HasColumnName("discount_type").HasConversion<int>();
            cp.Property(d => d.Value).HasColumnName("discount_value").HasPrecision(18, 4);
            cp.Property(d => d.MinOrderAmount).HasColumnName("min_order_amount").HasPrecision(18, 2);
            cp.Property(d => d.MaxDiscountAmount).HasColumnName("max_discount_amount").HasPrecision(18, 2);
        });

        builder.Ignore(x => x.RemainingQuantity);
        // IsWithinValidPeriod 是实例方法且带参数，不能直接 Ignore，改用忽略其行为
        // 在领域层通过方法调用判断，这里仅持久化字段。

        builder.HasIndex(x => x.Code).IsUnique();
        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => new { x.ValidFrom, x.ValidUntil });
    }
}

/// <summary>用户优惠券领取记录映射。</summary>
internal sealed class CouponClaimConfiguration : IEntityTypeConfiguration<CouponClaim>
{
    public void Configure(EntityTypeBuilder<CouponClaim> builder)
    {
        builder.ToTable("coupon_claims");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasConversion(StronglyTypedIdConverters.CouponClaimIdConverter)
            .HasColumnName("id");

        builder.Property(x => x.CouponId)
            .HasConversion(StronglyTypedIdConverters.CouponIdConverter)
            .HasColumnName("coupon_id");

        builder.Property(x => x.CustomerId).HasColumnName("customer_id");
        builder.Property(x => x.TotalQuantity).HasColumnName("total_quantity");
        builder.Property(x => x.UsedQuantity).HasColumnName("used_quantity");
        builder.Property(x => x.IsFrozen).HasColumnName("is_frozen");
        builder.Property(x => x.ClaimedOn).HasColumnName("claimed_on");
        builder.Property(x => x.CreatedOn).HasColumnName("created_on");
        builder.Property(x => x.UpdatedOn).HasColumnName("updated_on");

        builder.Ignore(x => x.RemainingQuantity);
        builder.Ignore(x => x.IsUsable);

        builder.HasIndex(x => new { x.CouponId, x.CustomerId }).IsUnique();
        builder.HasIndex(x => x.CustomerId);
    }
}
