using DDDJNet.Shared.Specifications;

namespace DDDJNet.Domain.SeedWork;

/// <summary>
/// 仓储接口（泛型版）。仓储是"聚合根的集合"的抽象，对外提供加载与持久化能力，
/// 对内隐藏具体的持久化技术（EF Core / SqlSugar / Mongo 等）。
/// <para>
/// 注意：仓储以"聚合根"为单位，不返回内部实体——这是 DDD 的纪律，避免聚合被外部拆得稀碎。
/// </para>
/// </summary>
/// <typeparam name="TAggregate">聚合根类型。</typeparam>
/// <typeparam name="TId">主键类型。</typeparam>
public interface IRepository<TAggregate, in TId>
    where TAggregate : AggregateRoot<TId>
    where TId : notnull
{
    /// <summary>按 Id 加载聚合根，找不到返回 null。</summary>
    Task<TAggregate?> GetByIdAsync(TId id, CancellationToken cancellationToken = default);

    /// <summary>按规约查询单个聚合根。</summary>
    Task<TAggregate?> FirstOrDefaultAsync(Specification<TAggregate> specification, CancellationToken cancellationToken = default);

    /// <summary>按规约查询列表。</summary>
    Task<IReadOnlyList<TAggregate>> FindAsync(Specification<TAggregate> specification, CancellationToken cancellationToken = default);

    /// <summary>新增一个聚合根。</summary>
    Task AddAsync(TAggregate aggregate, CancellationToken cancellationToken = default);

    /// <summary>是否存在满足规约的聚合根。</summary>
    Task<bool> AnyAsync(Specification<TAggregate> specification, CancellationToken cancellationToken = default);

    /// <summary>工作单元引用，用于显式提交。聚合根修改后需要调用 <c>UnitOfWork.SaveChangesAsync</c>。</summary>
    IUnitOfWork UnitOfWork { get; }
}

/// <summary>
/// 工作单元（Unit of Work）。把"一组改动"打包成一次事务提交，要么全成、要么全败。
/// 仓储负责"装填"，工作单元负责"扣扳机"。
/// </summary>
public interface IUnitOfWork
{
    /// <summary>提交所有变更并返回受影响行数。</summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
