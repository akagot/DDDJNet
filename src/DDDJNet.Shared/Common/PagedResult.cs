namespace DDDJNet.Shared.Common;

/// <summary>
/// 分页结果。查询列表接口的标准返回结构，前端拿来就能渲染分页器。
/// </summary>
/// <typeparam name="T">列表元素类型。</typeparam>
/// <param name="Items">当前页数据。</param>
/// <param name="TotalCount">符合条件的总记录数。</param>
/// <param name="Page">当前页码（从 1 开始）。</param>
/// <param name="PageSize">每页大小。</param>
public sealed record PagedResult<T>(
    IReadOnlyList<T> Items,
    long TotalCount,
    int Page,
    int PageSize)
{
    /// <summary>总页数。</summary>
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);

    /// <summary>是否还有下一页。</summary>
    public bool HasNextPage => Page < TotalPages;

    /// <summary>是否还有上一页。</summary>
    public bool HasPreviousPage => Page > 1;
}
