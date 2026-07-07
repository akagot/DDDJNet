using CleanArch.Ddd.Domain.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CleanArch.Ddd.Infrastructure.Persistence.Configurations;

/// <summary>
/// 商品聚合的 EF Core 映射配置。
/// 仓储实现不感知任何 ORM 细节，所有 ORM 相关配置都集中在此处。
/// 这是典型的"基础设施层适配领域模型"模式。
/// </summary>
internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products");

        // 强类型 Id：在数据库中存储为原始 Guid
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id)
            .HasConversion(id => id.Value, value => new ProductId(value))
            .ValueGeneratedNever();

        builder.Property(p => p.Name).HasMaxLength(200).IsRequired();
        builder.Property(p => p.Description).HasMaxLength(2000).IsRequired(false);

        builder.Property(p => p.Sku).HasMaxLength(32).IsRequired();
        builder.HasIndex(p => p.Sku).IsUnique();

        // 拥有的值对象：Money 拆为两列
        builder.OwnsOne(p => p.Price, money =>
        {
            money.Property(m => m.Amount).HasColumnName("price_amount").HasPrecision(18, 2).IsRequired();
            money.Property(m => m.Currency).HasColumnName("price_currency").HasMaxLength(3).IsRequired();
        });

        builder.Property(p => p.Stock).IsRequired();
        builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(20).IsRequired();

        builder.Property(p => p.ConcurrencyStamp).IsConcurrencyToken().HasMaxLength(64).IsRequired();

        builder.Property(p => p.CreatedAt).IsRequired();
        builder.Property(p => p.CreatedBy).HasMaxLength(64);
        builder.Property(p => p.UpdatedAt);
        builder.Property(p => p.UpdatedBy).HasMaxLength(64);

        builder.Property(p => p.IsDeleted).IsRequired();
        builder.Property(p => p.DeletedAt);
        builder.HasIndex(p => p.IsDeleted);
        builder.HasIndex(p => new { p.IsDeleted, p.Status });

        // 软删除全局过滤器
        builder.HasQueryFilter(p => !p.IsDeleted);
    }
}
