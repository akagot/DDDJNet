using System.Linq.Expressions;
using DDDJNet.Shared.Common;
using DDDJNet.Shared.Specifications;
using Microsoft.EntityFrameworkCore;

namespace DDDJNet.Infrastructure.Persistence;

/// <summary>
/// EF Core 版的规约评估器（默认实现）。
/// 把 <see cref="ISpecification{T}"/> / <see cref="QuerySpec{T}"/> 应用到 EF Core 的 <see cref="IQueryable{T}"/>，
/// 由 EF Core 翻译为 SQL。
/// <para>
/// 灵感来自 Ardalis.Specification 库，但本实现更轻量——
/// 只支持 Where / OrderBy / OrderByDescending / GroupBy / Skip / Take / AsNoTracking，
/// 够 90% 业务场景使用。如需 Include / AsSplitQuery 等高级特性，可在此基础上扩展。</para>
/// </summary>
public sealed class EfSpecificationEvaluator : ISpecificationEvaluator
{
    /// <summary>单例：评估器无状态。</summary>
    public static readonly EfSpecificationEvaluator Instance = new();

    public IQueryable<TResult> GetQuery<TResult>(IQueryable<TResult> input, ISpecification<TResult>? specification = null)
    {
        if (specification is null)
            return input;

        var query = input;

        // 1. Where 条件
        if (specification.Criteria is not null)
            query = query.Where(specification.Criteria);

        // 2. 排序
        if (specification.OrderByExpression is not null)
            query = query.OrderBy(specification.OrderByExpression);

        if (specification.OrderByDescendingExpression is not null)
            query = query.OrderByDescending(specification.OrderByDescendingExpression);

        // 3. 分页
        if (specification.IsPagingEnabled)
        {
            if (specification.Skip is not null)
                query = query.Skip(specification.Skip.Value);
            if (specification.Take is not null)
                query = query.Take(specification.Take.Value);
        }

        // 4. AsNoTracking（反射调用，兼容值类型 / 引用类型）
        if (specification.AsNoTracking && typeof(TResult).IsClass)
        {
            var asNoTrackingMethod = typeof(EntityFrameworkQueryableExtensions)
                .GetMethods()
                .First(m => m.Name == nameof(EntityFrameworkQueryableExtensions.AsNoTracking)
                            && m.GetParameters().Length == 1
                            && m.IsGenericMethodDefinition)
                .MakeGenericMethod(typeof(TResult));
            query = (IQueryable<TResult>)asNoTrackingMethod.Invoke(null, [query])!;
        }

        return query;
    }
}

/// <summary>
/// 仓储扩展:把规约对象转成 <see cref="IQueryable{T}"/>,供仓储内部使用。
/// </summary>
public static class EfRepositoryExtensions
{
    /// <summary>应用规约并返回 IQueryable,可继续 .Include / .Select 等链式调用。</summary>
    public static IQueryable<T> ApplySpec<T>(this IQueryable<T> source, ISpecification<T>? spec) =>
        EfSpecificationEvaluator.Instance.GetQuery(source, spec);

    /// <summary>按规约查询 + 分页,返回 <see cref="PagedResult{T}"/>。</summary>
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> source,
        ISpecification<T> spec,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var pageSpec = ApplySpecToPage(spec, page, pageSize);
        var pagedQuery = EfSpecificationEvaluator.Instance.GetQuery(source, pageSpec);
        var totalQuery = EfSpecificationEvaluator.Instance.GetQuery(source, spec);

        var items = await pagedQuery.ToListAsync(cancellationToken);
        var total = await totalQuery.CountAsync(cancellationToken);

        return new PagedResult<T>(items, total, page, pageSize);
    }

    private static ISpecification<T> ApplySpecToPage<T>(ISpecification<T> source, int page, int pageSize) =>
        source is QuerySpec<T> q
            ? q with { Skip = (page - 1) * pageSize, Take = pageSize, IsPagingEnabled = true }
            : new QuerySpec<T>
            {
                Criteria = source.Criteria,
                OrderByExpression = source.OrderByExpression,
                OrderByDescendingExpression = source.OrderByDescendingExpression,
                GroupByExpression = source.GroupByExpression,
                AsNoTracking = source.AsNoTracking,
                Skip = (page - 1) * pageSize,
                Take = pageSize,
                IsPagingEnabled = true,
            };
}
