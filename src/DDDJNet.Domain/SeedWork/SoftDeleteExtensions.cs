using DDDJNet.Shared.Common;

namespace DDDJNet.Domain.SeedWork;

/// <summary>
/// 软删除扩展方法(为已实现 <see cref="ISoftDeletable"/> 的实体提供"软删除 / 恢复 / 过滤"操作)。
/// </summary>
public static class SoftDeleteExtensions
{
    /// <summary>标记为已删除(不会真的 DELETE,只翻 IsDeleted 位)。</summary>
    public static void SoftDelete(this ISoftDeletable entity, IDateTimeProvider clock)
    {
        Guard.AgainstNull(entity);
        if (entity.IsDeleted) return;
        entity.IsDeleted = true;
        entity.DeletedOn = clock.UtcNow;
    }

    /// <summary>恢复已软删除的实体。</summary>
    public static void Restore(this ISoftDeletable entity)
    {
        Guard.AgainstNull(entity);
        if (!entity.IsDeleted) return;
        entity.IsDeleted = false;
        entity.DeletedOn = null;
    }

    /// <summary>构建"未删除"过滤器,常用于 EF Core 全局查询过滤器。</summary>
    public static System.Linq.Expressions.Expression<Func<TEntity, bool>> NotDeletedFilter<TEntity>()
        where TEntity : ISoftDeletable
    {
        return e => !e.IsDeleted;
    }
}
