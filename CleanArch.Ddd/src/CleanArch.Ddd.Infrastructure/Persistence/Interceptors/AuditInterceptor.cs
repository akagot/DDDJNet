using CleanArch.Ddd.Domain.SeedWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace CleanArch.Ddd.Infrastructure.Persistence.Interceptors;

/// <summary>
/// 审计字段自动填充拦截器。
/// 在 SaveChanges 时根据 IAuditable/ISoftDeletable 接口自动填充字段，
/// 避免在每个 Handler / 实体中重复编写审计逻辑。
/// </summary>
public sealed class AuditInterceptor : SaveChangesInterceptor
{
    private readonly ICurrentUser _currentUser;
    private readonly IDateTimeProvider _dateTimeProvider;

    public AuditInterceptor(ICurrentUser currentUser, IDateTimeProvider dateTimeProvider)
    {
        _currentUser = currentUser;
        _dateTimeProvider = dateTimeProvider;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        var ctx = eventData.Context;
        if (ctx is null)
        {
            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        var now = _dateTimeProvider.UtcNow;
        var user = _currentUser.Id ?? "system";

        foreach (var entry in ctx.ChangeTracker.Entries())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    if (entry.Entity is IAuditable addAuditable)
                    {
                        addAuditable.CreatedAt = now;
                        addAuditable.CreatedBy = user;
                    }
                    break;

                case EntityState.Modified:
                    if (entry.Entity is IAuditable modAuditable)
                    {
                        modAuditable.UpdatedAt = now;
                        modAuditable.UpdatedBy = user;
                    }
                    break;

                case EntityState.Deleted:
                    // 软删除：把 Deleted 改为 Modified 并填充 ISoftDeletable 字段
                    if (entry.Entity is ISoftDeletable softDeletable)
                    {
                        entry.State = EntityState.Modified;
                        softDeletable.IsDeleted = true;
                        softDeletable.DeletedAt = now;
                    }
                    break;
            }
        }

        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }
}
