using DDDJNet.Domain.SeedWork;
using DDDJNet.Shared.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace DDDJNet.Infrastructure.Persistence.Interceptors;

/// <summary>
/// 软删除 SaveChanges 拦截器 —— 把 <c>EntityState.Deleted</c> 的 <see cref="ISoftDeletable"/>
/// 实体改为 <c>Modified</c> + 设置 <c>IsDeleted = true</c> + <c>DeletedOn</c>。
/// <para>
/// 这样可以：
/// <list type="bullet">
/// <item>保留数据用于审计 / 恢复</item>
/// <item>EF Core 的 <c>HasQueryFilter</c> 自动过滤已删除数据</item>
/// <item>业务代码保持 <c>Remove(...)</c> 调用习惯,无需改 API</item>
/// </list>
/// </para>
/// <para>
/// <b>如何彻底删除？</b>如果真的需要物理删除,直接用 <c>dbContext.Set&lt;T&gt;().Where(...).ExecuteDeleteAsync()</c>
/// —— <c>ExecuteDelete</c> 走 SQL DELETE,不会进入 EF 拦截器链。
/// </para>
/// </summary>
public sealed class SoftDeleteSaveChangesInterceptor(
    IDateTimeProvider clock) : SaveChangesInterceptor
{
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        ApplySoftDelete(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        ApplySoftDelete(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    private void ApplySoftDelete(DbContext? context)
    {
        if (context is null) return;

        var now = clock.UtcNow;

        foreach (EntityEntry<ISoftDeletable> entry in context.ChangeTracker.Entries<ISoftDeletable>())
        {
            if (entry.State != EntityState.Deleted) continue;

            // 改为 Modified + 设置软删除字段。
            entry.State = EntityState.Modified;
            entry.Entity.IsDeleted = true;
            entry.Entity.DeletedOn = now;
        }
    }
}
