using CleanArch.Ddd.Domain.Products;
using CleanArch.Ddd.Infrastructure.Persistence.Configurations;
using CleanArch.Ddd.Infrastructure.Persistence.Interceptors;
using Microsoft.EntityFrameworkCore;

namespace CleanArch.Ddd.Infrastructure.Persistence;

/// <summary>
/// 应用主 DbContext。
/// 仅引用领域层聚合根，配置通过 IEntityTypeConfiguration 单独组织。
/// </summary>
public sealed class AppDbContext : DbContext
{
    private readonly AuditInterceptor _auditInterceptor;
    private readonly DomainEventInterceptor _domainEventInterceptor;

    public AppDbContext(
        DbContextOptions<AppDbContext> options,
        AuditInterceptor auditInterceptor,
        DomainEventInterceptor domainEventInterceptor) : base(options)
    {
        _auditInterceptor = auditInterceptor;
        _domainEventInterceptor = domainEventInterceptor;
    }

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // 仅扫描当前基础设施程序集中的 IEntityTypeConfiguration
        // 每个聚合的软删除过滤在对应 IEntityTypeConfiguration 中显式声明
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ProductConfiguration).Assembly);

        base.OnModelCreating(modelBuilder);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // 注册拦截器顺序：审计在前、领域事件在后
        optionsBuilder.AddInterceptors(_auditInterceptor, _domainEventInterceptor);
        optionsBuilder.EnableSensitiveDataLogging(false);
        optionsBuilder.EnableDetailedErrors(false);
    }
}
