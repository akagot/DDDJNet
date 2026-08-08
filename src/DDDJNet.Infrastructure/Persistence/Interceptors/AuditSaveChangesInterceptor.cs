using DDDJNet.Application.Common.Interfaces;
using DDDJNet.Domain.SeedWork;
using DDDJNet.Shared.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace DDDJNet.Infrastructure.Persistence.Interceptors;

/// <summary>
/// 审计 SaveChanges 拦截器 —— 自动填充 <see cref="IAuditableEntity"/> 的 CreatedOn / UpdatedOn 字段。
/// <para>
/// 设计原则：
/// <list type="bullet">
/// <item>完全无侵入 —— 业务代码不需要在每个 Create/Update 处手动赋值。</item>
/// <item>统一时间源 —— 全部用 <see cref="IDateTimeProvider"/>，方便测试时注入假时钟。</item>
/// <item>支持多租户 —— CreatedBy / UpdatedBy 可读自 <c>ICurrentUser</c>。</item>
/// </list>
/// </para>
/// </summary>
public sealed class AuditSaveChangesInterceptor(
    IDateTimeProvider clock,
    ICurrentUser currentUser) : SaveChangesInterceptor
{
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        ApplyAudit(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        ApplyAudit(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    private void ApplyAudit(DbContext? context)
    {
        if (context is null) return;

        var now = clock.UtcNow;
        var userId = currentUser.Id;

        foreach (EntityEntry<IAuditableEntity> entry in context.ChangeTracker.Entries<IAuditableEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    SetProperty(entry.Entity, e => e.CreatedOn, now, entry);
                    if (!string.IsNullOrEmpty(userId))
                        SetCreatedByIfPresent(entry.Entity, userId);
                    break;

                case EntityState.Modified:
                    // CreatedOn 不允许被业务侧修改。
                    entry.Property(nameof(IAuditableEntity.CreatedOn)).IsModified = false;
                    SetProperty(entry.Entity, e => e.UpdatedOn, (DateTime?)now, entry);
                    if (!string.IsNullOrEmpty(userId))
                        SetUpdatedByIfPresent(entry.Entity, userId);
                    break;
            }
        }
    }

    private static void SetProperty<TProperty>(
        IAuditableEntity entity,
        Func<IAuditableEntity, TProperty> selector,
        TProperty value,
        EntityEntry entry)
    {
        var propName = ((System.Reflection.PropertyInfo)((System.Linq.Expressions.MemberExpression)
            ((System.Linq.Expressions.LambdaExpression)(
                (System.Linq.Expressions.Expression<Func<IAuditableEntity, TProperty>>)((e) => selector(e)))
            ).Body).Member).Name;

        if (entry.Property(propName) is { } propEntry)
        {
            propEntry.CurrentValue = value;
        }
    }

    private static void SetCreatedByIfPresent(IAuditableEntity entity, string userId)
    {
        // 通过反射设置 CreatedBy(若该属性存在)。
        var prop = entity.GetType().GetProperty("CreatedBy");
        if (prop?.CanWrite == true && prop.PropertyType == typeof(string))
        {
            prop.SetValue(entity, userId);
        }
    }

    private static void SetUpdatedByIfPresent(IAuditableEntity entity, string userId)
    {
        var prop = entity.GetType().GetProperty("UpdatedBy");
        if (prop?.CanWrite == true && prop.PropertyType == typeof(string))
        {
            prop.SetValue(entity, userId);
        }
    }
}
