using System.Linq.Expressions;

namespace DDDJNet.Shared.Specifications;

/// <summary>
/// 规约评估器：把 <see cref="Specification{T}"/> 应用到 <see cref="IQueryable{T}"/>，
/// 让仓储层可以用"规约对象"作为查询条件，EF Core 内部会翻译为 SQL。
/// <para>
/// 灵感来自 Ardalis.Specification 库，但本实现更轻量——只支持最常用的 Where/Order/AsNoTracking，
/// 够 90% 业务场景用。如需 Include/AsSplitQuery 等高级特性，参考 <c>Ardalis.Specification.EntityFrameworkCore</c>。
/// </para>
/// <para>
/// <b>设计原则</b>：本类定义在 <c>Shared</c> 项目，<b>不依赖 EF Core</b>。
/// 仓储层（<c>Infrastructure</c>）负责把规约真正"翻译"成 EF Core 查询；其他场景（如内存集合）也能用。</para>
/// </summary>
public interface ISpecificationEvaluator
{
    /// <summary>把规约应用到 IQueryable，返回"已经被过滤/排序/追踪配置"的查询。</summary>
    IQueryable<TResult> GetQuery<TResult>(IQueryable<TResult> input, ISpecification<TResult>? specification = null);
}

/// <summary>
/// 强类型的"查询规约"——把"过滤 + 排序 + 分页 + 是否追踪"集中到一个对象里。
/// 这是规约模式 + 查询对象（Query Object）的混合体，对仓储层最友好。</summary>
/// <typeparam name="T">实体类型。</typeparam>
public interface ISpecification<T>
{
    /// <summary>Where 条件（可为 null）。</summary>
    Expression<Func<T, bool>>? Criteria { get; }

    /// <summary>升序排序（可为 null）。</summary>
    Expression<Func<T, object>>? OrderByExpression { get; }

    /// <summary>降序排序（可为 null）。</summary>
    Expression<Func<T, object>>? OrderByDescendingExpression { get; }

    /// <summary>分组字段（可为 null）。</summary>
    Expression<Func<T, object>>? GroupByExpression { get; }

    /// <summary>跳过条数（分页用）。</summary>
    int? Skip { get; }

    /// <summary>取多少条（分页用）。</summary>
    int? Take { get; }

    /// <summary>是否走 AsNoTracking（默认 true，只读场景必备）。</summary>
    bool AsNoTracking { get; }

    /// <summary>是否分页查询（多结果）。</summary>
    bool IsPagingEnabled { get; }
}

/// <summary>
/// 强类型的"查询规约"——把"过滤 + 排序 + 分页 + 是否追踪"集中到一个对象里。
/// 这是规约模式 + 查询对象（Query Object）的混合体，对仓储层最友好。</summary>
/// <typeparam name="T">实体类型。</typeparam>
public sealed record QuerySpec<T> : ISpecification<T>
{
    /// <inheritdoc />
    public Expression<Func<T, bool>>? Criteria { get; init; }

    /// <inheritdoc />
    public Expression<Func<T, object>>? OrderByExpression { get; init; }

    /// <inheritdoc />
    public Expression<Func<T, object>>? OrderByDescendingExpression { get; init; }

    /// <inheritdoc />
    public Expression<Func<T, object>>? GroupByExpression { get; init; }

    /// <inheritdoc />
    public int? Skip { get; init; }

    /// <inheritdoc />
    public int? Take { get; init; }

    /// <inheritdoc />
    public bool AsNoTracking { get; init; } = true;

    /// <inheritdoc />
    public bool IsPagingEnabled { get; init; }

    /// <summary>构造一个带 Where 条件的查询规约。</summary>
    public static QuerySpec<T> Where(Expression<Func<T, bool>> predicate) =>
        new() { Criteria = predicate };

    /// <summary>构造分页查询规约。</summary>
    public static QuerySpec<T> Page(int page, int pageSize) =>
        new()
        {
            Skip = (page - 1) * pageSize,
            Take = pageSize,
            IsPagingEnabled = true,
        };

    /// <summary>排序。</summary>
    public QuerySpec<T> OrderBy(Expression<Func<T, object>> orderBy) =>
        this with { OrderByExpression = orderBy };

    /// <summary>降序排序。</summary>
    public QuerySpec<T> OrderByDescending(Expression<Func<T, object>> orderBy) =>
        this with { OrderByDescendingExpression = orderBy };

    /// <summary>分组。</summary>
    public QuerySpec<T> GroupBy(Expression<Func<T, object>> groupBy) =>
        this with { GroupByExpression = groupBy };

    /// <summary>切换为可追踪（默认 false，写场景必备）。</summary>
    public QuerySpec<T> Tracked() => this with { AsNoTracking = false };
}
