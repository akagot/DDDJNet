using DDDJNet.Domain.SeedWork;
using DDDJNet.Shared.Specifications;
using Microsoft.EntityFrameworkCore;

namespace DDDJNet.Infrastructure.Persistence.Repositories;

/// <summary>
/// 仓储基类。把"通用的 CRUD + 规约查询"实现收口在这里，子类只补充专属方法。
/// </summary>
/// <typeparam name="TAggregate">聚合根类型。</typeparam>
/// <typeparam name="TId">主键类型。</typeparam>
internal abstract class Repository<TAggregate, TId>(ApplicationDbContext context)
    : IRepository<TAggregate, TId>
    where TAggregate : AggregateRoot<TId>
    where TId : notnull
{
    protected ApplicationDbContext Context { get; } = context;
    protected DbSet<TAggregate> DbSet { get; } = context.Set<TAggregate>();

    /// <inheritdoc/>
    public IUnitOfWork UnitOfWork => context;

    /// <inheritdoc/>
    public Task<TAggregate?> GetByIdAsync(TId id, CancellationToken cancellationToken = default) =>
        DbSet.FindAsync(new object?[] { id }, cancellationToken).AsTask();

    /// <inheritdoc/>
    public Task<TAggregate?> FirstOrDefaultAsync(Specification<TAggregate> specification, CancellationToken cancellationToken = default) =>
        DbSet.FirstOrDefaultAsync(specification.ToExpression(), cancellationToken);

    /// <inheritdoc/>
    public Task<IReadOnlyList<TAggregate>> FindAsync(Specification<TAggregate> specification, CancellationToken cancellationToken = default) =>
        DbSet.Where(specification.ToExpression()).ToListAsync(cancellationToken)
            .ContinueWith(t => (IReadOnlyList<TAggregate>)t.Result, cancellationToken);

    /// <inheritdoc/>
    public Task<bool> AnyAsync(Specification<TAggregate> specification, CancellationToken cancellationToken = default) =>
        DbSet.AnyAsync(specification.ToExpression(), cancellationToken);

    /// <inheritdoc/>
    public Task AddAsync(TAggregate aggregate, CancellationToken cancellationToken = default) =>
        DbSet.AddAsync(aggregate, cancellationToken).AsTask();
}
