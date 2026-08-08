using DDDJNet.Application.Common.Interfaces;
using DDDJNet.Domain.Inventory;
using DDDJNet.Domain.Inventory.Items;
using DDDJNet.Domain.SeedWork;
using DDDJNet.Shared.Common;
using MediatR;

namespace DDDJNet.Application.Inventory.Items;

/// <summary>
/// 库存项 DTO。
/// </summary>
public sealed record InventoryItemDto(
    Guid Id,
    Guid ProductId,
    string Sku,
    string Warehouse,
    int OnHand,
    int Reserved,
    int Available,
    int LowStockThreshold,
    bool IsLowStock)
{
    public static InventoryItemDto From(InventoryItem item) => new(
        item.Id.Value,
        item.ProductId,
        item.Sku,
        item.Warehouse,
        item.OnHand,
        item.Reserved,
        item.Available,
        item.LowStockThreshold,
        item.IsLowStock);
}

/// <summary>创建库存项命令。</summary>
public sealed record CreateInventoryItemCommand(
    Guid ProductId, string Sku, int InitialOnHand, string Warehouse = "DEFAULT", int LowStockThreshold = 10)
    : IRequest<Result<InventoryItemDto>>;

public sealed class CreateInventoryItemHandler(IInventoryRepository repository)
    : IRequestHandler<CreateInventoryItemCommand, Result<InventoryItemDto>>
{
    public async Task<Result<InventoryItemDto>> Handle(CreateInventoryItemCommand request, CancellationToken cancellationToken)
    {
        var result = InventoryItem.Create(request.ProductId, request.Sku, request.InitialOnHand, request.Warehouse, request.LowStockThreshold);
        if (result.IsFailure) return result.Error;

        await repository.AddAsync(result.Value, cancellationToken);
        await repository.UnitOfWork.SaveChangesAsync(cancellationToken);
        return InventoryItemDto.From(result.Value);
    }
}

/// <summary>查询库存项命令。</summary>
public sealed record GetInventoryBySkuQuery(string Sku, string Warehouse = "DEFAULT")
    : IRequest<Result<InventoryItemDto>>;

public sealed class GetInventoryBySkuHandler(IInventoryRepository repository)
    : IRequestHandler<GetInventoryBySkuQuery, Result<InventoryItemDto>>
{
    public async Task<Result<InventoryItemDto>> Handle(GetInventoryBySkuQuery request, CancellationToken cancellationToken)
    {
        var item = await repository.GetBySkuAsync(request.Sku, request.Warehouse, cancellationToken);
        return item is null
            ? Error.NotFound("inventory.not_found", $"SKU {request.Sku} 在仓库 {request.Warehouse} 中找不到。")
            : InventoryItemDto.From(item);
    }
}

/// <summary>预占库存命令（订单创建时调用）。</summary>
public sealed record ReserveStockCommand(Guid InventoryItemId, int Quantity, string OrderReference)
    : IRequest<Result<InventoryItemDto>>;

public sealed class ReserveStockHandler(IInventoryRepository repository)
    : IRequestHandler<ReserveStockCommand, Result<InventoryItemDto>>
{
    public async Task<Result<InventoryItemDto>> Handle(ReserveStockCommand request, CancellationToken cancellationToken)
    {
        var item = await repository.GetByIdAsync(InventoryItemId.From(request.InventoryItemId), cancellationToken);
        if (item is null)
            return Error.NotFound("inventory.not_found", $"库存项 {request.InventoryItemId} 不存在。");

        var reserve = item.Reserve(request.Quantity, request.OrderReference);
        if (reserve.IsFailure) return reserve.Error;

        await repository.UnitOfWork.SaveChangesAsync(cancellationToken);
        return InventoryItemDto.From(item);
    }
}

/// <summary>释放预占命令（订单取消时调用）。</summary>
public sealed record ReleaseStockCommand(Guid InventoryItemId, int Quantity, string OrderReference)
    : IRequest<Result<InventoryItemDto>>;

public sealed class ReleaseStockHandler(IInventoryRepository repository)
    : IRequestHandler<ReleaseStockCommand, Result<InventoryItemDto>>
{
    public async Task<Result<InventoryItemDto>> Handle(ReleaseStockCommand request, CancellationToken cancellationToken)
    {
        var item = await repository.GetByIdAsync(InventoryItemId.From(request.InventoryItemId), cancellationToken);
        if (item is null) return Error.NotFound("inventory.not_found", $"库存项 {request.InventoryItemId} 不存在。");

        var release = item.Release(request.Quantity, request.OrderReference);
        if (release.IsFailure) return release.Error;

        await repository.UnitOfWork.SaveChangesAsync(cancellationToken);
        return InventoryItemDto.From(item);
    }
}

/// <summary>采购入库命令。</summary>
public sealed record ReplenishStockCommand(Guid InventoryItemId, int Quantity, string PurchaseOrderRef)
    : IRequest<Result<InventoryItemDto>>;

public sealed class ReplenishStockHandler(IInventoryRepository repository)
    : IRequestHandler<ReplenishStockCommand, Result<InventoryItemDto>>
{
    public async Task<Result<InventoryItemDto>> Handle(ReplenishStockCommand request, CancellationToken cancellationToken)
    {
        var item = await repository.GetByIdAsync(InventoryItemId.From(request.InventoryItemId), cancellationToken);
        if (item is null) return Error.NotFound("inventory.not_found", $"库存项 {request.InventoryItemId} 不存在。");

        var replenish = item.Replenish(request.Quantity, request.PurchaseOrderRef);
        if (replenish.IsFailure) return replenish.Error;

        await repository.UnitOfWork.SaveChangesAsync(cancellationToken);
        return InventoryItemDto.From(item);
    }
}

/// <summary>查询低库存列表。</summary>
public sealed record GetLowStockQuery : IRequest<Result<IReadOnlyList<InventoryItemDto>>>;

public sealed class GetLowStockHandler(IInventoryRepository repository)
    : IRequestHandler<GetLowStockQuery, Result<IReadOnlyList<InventoryItemDto>>>
{
    public async Task<Result<IReadOnlyList<InventoryItemDto>>> Handle(GetLowStockQuery request, CancellationToken cancellationToken)
    {
        var list = await repository.GetLowStockAsync(cancellationToken);
        return list.Select(InventoryItemDto.From).ToList();
    }
}
