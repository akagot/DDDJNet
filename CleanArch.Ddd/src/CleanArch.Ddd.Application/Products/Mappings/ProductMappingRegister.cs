using CleanArch.Ddd.Application.Products.Dtos;
using CleanArch.Ddd.Domain.Products;
using Mapster;

namespace CleanArch.Ddd.Application.Products.Mappings;

/// <summary>
/// 商品聚合到 DTO 的映射注册。
/// 使用 Mapster 的 Register 模式，将映射逻辑集中、可测试。
/// </summary>
public sealed class ProductMappingRegister : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Product, ProductDto>()
            .Map(d => d.Id, s => s.Id.Value)
            .Map(d => d.PriceAmount, s => s.Price.Amount)
            .Map(d => d.PriceCurrency, s => s.Price.Currency)
            .Map(d => d.ConcurrencyStamp, s => s.ConcurrencyStamp)
            .IgnoreNullValues(true);
    }
}
