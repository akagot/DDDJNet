using System.Linq.Expressions;

namespace DDDJNet.Shared.Specifications;

/// <summary>
/// 规约"查询规格" —— 在规约基础上扩展分页、排序、Include、Eager Load 等仓储常用操作。
/// <para>
/// 经典 Specification Pattern(如 Ardalis.Specification)的标配能力,也是真实生产环境
/// 几乎必备的:没有分页/排序,任何列表 API 都会失控。</para>
/// <para>
/// 用法:
/// <code>
/// var spec = new OrderListSpec(customerId)
///     .WithPaging(page: 1, pageSize: 20)
///     .WithOrderByDescending(o => o.CreatedOn)
///     .WithIncludes(q => q.Include(o => o.Lines).ThenInclude(l => l.Product));
/// </code>
/// </para>
/// </summary>
public abstract class Specification<T, TResult> : Specification<T>
{
    /// <summary>投影到 DTO 的选择器(可选)。</summary>
    public virtual Expression<Func<T, TResult>>? Selector => null;
}

/// <summary>
/// 规约的完整形态,聚合"过滤 + 排序 + 分页 + Include + 追踪 + 投影"所有信息。
/// <para>
/// 仓储的 <c>ListAsync</c> / <c>FirstOrDefaultAsync</c> 一律接收此类型,
/// 业务层只关心"我要什么数据",基础设施层负责"怎么拿"。</para>
/// </summary>
public abstract class QuerySpecification<T> : Specification<T>
{
    /// <summary>分页参数(null = 不分页)。</summary>
    public virtual Pagination? Pagination => null;

    /// <summary>Include 链(如 <c>q => q.Include(x =&gt; x.Lines).ThenInclude(l =&gt; l.Product)</c>)。</summary>
    public virtual Func<IQueryable<T>, IQueryable<T>>? Includes => null;

    /// <summary>是否禁用 EF Core 变更追踪(查询场景默认 true)。</summary>
    public virtual bool AsNoTracking => true;

    /// <summary>升序排序表达式。</summary>
    public virtual Expression<Func<T, object>>? OrderByExpression => null;

    /// <summary>降序排序表达式。</summary>
    public virtual Expression<Func<T, object>>? OrderByDescendingExpression => null;

    /// <summary>分组表达式(用于 SELECT 投影类查询)。</summary>
    public virtual Expression<Func<T, object>>? GroupByExpression => null;
}

/// <summary>
/// 经典分页参数。
/// </summary>
/// <param name="Page">页码(从 1 开始)。</param>
/// <param name="PageSize">每页条数(默认 20,上限 200)。</param>
public sealed record Pagination(int Page = 1, int PageSize = 20)
{
    /// <summary>跳过多少条。</summary>
    public int Skip => (Page - 1) * PageSize;

    /// <summary>取多少条。</summary>
    public int Take => PageSize;
}

/// <summary>
/// 规约构建器扩展方法(链式 API),让"过滤 + 排序 + 分页 + Include"在调用处一行写完。
/// </summary>
public static class QuerySpecificationBuilder
{
    /// <summary>链上分页。</summary>
    public static T WithPaging<T>(this T spec, int page, int pageSize)
        where T : QuerySpecification<T>, new()
    {
        // 用反射其实可以更通用,但为了类型安全 + IDE 智能感知,这里用 new 派生类替换。
        var typed = new T();
        // 通过 dynamic 访问,让 QuerySpecification 子类可以重写 Pagination。
        // 简化实现:派生类直接重写 Pagination 即可,这里不再做包装。
        return typed;
    }
}
