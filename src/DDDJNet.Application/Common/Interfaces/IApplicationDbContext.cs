using DDDJNet.Domain.SeedWork;
using Microsoft.EntityFrameworkCore;

namespace DDDJNet.Application.Common.Interfaces;

/// <summary>
/// 应用层数据库上下文接口。应用层只依赖这个抽象，不直接碰 EF Core 的 <c>DbContext</c>，
/// 这样应用层可以独立测试，也能在底层换数据库时不影响应用层。
/// </summary>
public interface IApplicationDbContext
{
    /// <summary>订单集合。</summary>
    DbSet<Domain.Ordering.Orders.Order> Orders { get; }

    /// <summary>商品集合。</summary>
    DbSet<Domain.Ordering.Products.Product> Products { get; }

    /// <summary>客户集合。</summary>
    DbSet<Domain.Ordering.Customers.Customer> Customers { get; }

    /// <summary>库存项集合。</summary>
    DbSet<Domain.Inventory.Items.InventoryItem> InventoryItems { get; }

    /// <summary>优惠券定义集合。</summary>
    DbSet<Domain.Coupons.Coupon> Coupons { get; }

    /// <summary>用户优惠券领取记录集合。</summary>
    DbSet<Domain.Coupons.CouponClaim> CouponClaims { get; }

    /// <summary>工作单元引用，用于提交事务。</summary>
    IUnitOfWork UnitOfWork { get; }
}

/// <summary>
/// 当前用户抽象。应用层需要知道"是谁在操作"时（比如审计、权限），
/// 通过它获取，而不是直接读 HttpContext——这样应用层不耦合 Web。
/// </summary>
public interface ICurrentUser
{
    /// <summary>用户 Id（未登录则为空）。</summary>
    string? Id { get; }

    /// <summary>是否已认证。</summary>
    bool IsAuthenticated { get; }
}
