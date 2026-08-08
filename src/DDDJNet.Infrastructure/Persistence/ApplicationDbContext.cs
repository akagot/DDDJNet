using DDDJNet.Application.Common.Interfaces;
using DDDJNet.Domain.Coupons;
using DDDJNet.Domain.Inventory.Items;
using DDDJNet.Domain.Ordering.Customers;
using DDDJNet.Domain.Ordering.Orders;
using DDDJNet.Domain.Ordering.Products;
using DDDJNet.Domain.Outbox;
using DDDJNet.Domain.SeedWork;
using DDDJNet.Infrastructure.Persistence.Configurations;
using DDDJNet.Infrastructure.Persistence.Interceptors;
using Microsoft.EntityFrameworkCore;

namespace DDDJNet.Infrastructure.Persistence;

/// <summary>
/// EF Core 数据库上下文实现。它是 <see cref="IApplicationDbContext"/> 的具体实现，
/// 同时也是 <see cref="IUnitOfWork"/>——一次 <see cref="SaveChangesAsync"/> 就是一次事务提交。
/// <para>
/// 这里只负责"集合注册"和"模型配置入口"，具体的字段映射规则全部下放到
/// <c>Configurations/</c> 目录下的 <c>IEntityTypeConfiguration&lt;T&gt;</c>，职责单一、易于维护。
/// </para>
/// </summary>
public class ApplicationDbContext : DbContext, IApplicationDbContext, IUnitOfWork
{
    private readonly DomainEventDispatchInterceptor _domainEventDispatchInterceptor;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        DomainEventDispatchInterceptor domainEventDispatchInterceptor) : base(options)
    {
        _domainEventDispatchInterceptor = domainEventDispatchInterceptor;
    }

    /// <inheritdoc/>
    public DbSet<Order> Orders => Set<Order>();

    /// <inheritdoc/>
    public DbSet<Product> Products => Set<Product>();

    /// <inheritdoc/>
    public DbSet<Customer> Customers => Set<Customer>();

    /// <inheritdoc/>
    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();

    /// <inheritdoc/>
    public DbSet<Coupon> Coupons => Set<Coupon>();

    /// <inheritdoc/>
    public DbSet<CouponClaim> CouponClaims => Set<CouponClaim>();

    /// <summary>Outbox 消息集合（Outbox Pattern）。</summary>
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    /// <inheritdoc/>
    IUnitOfWork IApplicationDbContext.UnitOfWork => this;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // 从当前程序集扫描所有 IEntityTypeConfiguration<> 并应用，无需手动一一注册。
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // 挂载领域事件分发拦截器：SaveChanges 时自动发布聚合根的领域事件。
        optionsBuilder.AddInterceptors(_domainEventDispatchInterceptor);
    }

    /// <summary>工作单元：提交所有变更。</summary>
    async Task<int> IUnitOfWork.SaveChangesAsync(CancellationToken cancellationToken) =>
        await base.SaveChangesAsync(cancellationToken);
}
