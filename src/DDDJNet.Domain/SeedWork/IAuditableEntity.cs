namespace DDDJNet.Domain.SeedWork;

/// <summary>
/// 可审计实体标记接口。让基础设施层的拦截器知道"这个实体需要自动填充创建/更新时间"，
/// 而不用在每个仓储里手写。配合 EF Core 的 <c>SaveChangesAsync</c> 拦截器使用。
/// </summary>
public interface IAuditableEntity
{
    /// <summary>创建时间（UTC）。</summary>
    DateTime CreatedOn { get; set; }

    /// <summary>最后更新时间（UTC）。</summary>
    DateTime? UpdatedOn { get; set; }
}

/// <summary>
/// 可软删除实体标记接口。软删除=不真正从数据库 DELETE，而是打一个标记，
/// 查询时自动过滤。好处是数据可恢复、可审计；坏处是要记得处理唯一约束等。
/// </summary>
public interface ISoftDeletable
{
    /// <summary>是否已删除。</summary>
    bool IsDeleted { get; set; }

    /// <summary>删除时间（UTC）。</summary>
    DateTime? DeletedOn { get; set; }
}
