using CleanArch.Ddd.Domain.SeedWork;

namespace CleanArch.Ddd.Domain.Repositories;

/// <summary>
/// 泛型仓储接口。仅暴露聚合根所需的最小集合，避免"上帝仓储"。
/// 不在此暴露 IQueryable，强制走显式方法以保持领域语义。
/// </summary>
/// <typeparam name="TAggregate">聚合根类型。</typeparam>
/// <typeparam name="TId">聚合标识类型。</typeparam>
public interface IRepository<TAggregate, in TId>
    where TAggregate : AggregateRoot<TId>
    where TId : notnull
{
    Task<TAggregate?> FindByIdAsync(TId id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TAggregate>> FindAllAsync(CancellationToken cancellationToken = default);

    Task AddAsync(TAggregate aggregate, CancellationToken cancellationToken = default);

    void Update(TAggregate aggregate);

    void Remove(TAggregate aggregate);

    Task<int> CountAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// 工作单元。负责原子提交一次或多个聚合的变更并派发领域事件。
/// </summary>
public interface IUnitOfWork : IDisposable
{
    /// <summary>
    /// 提交变更并派发领域事件。返回受影响的行数。
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
