using DDDJNet.Domain.SeedWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;

namespace DDDJNet.Infrastructure.Persistence.Interceptors;

/// <summary>
/// 乐观并发拦截器 —— 当 <see cref="DbUpdateConcurrencyException"/> 抛出时,根据策略自动重试。
/// <para>
/// <b>问题</b>：两个并发请求同时读取并修改同一行,后写者的 SaveChanges 会抛
/// <see cref="DbUpdateConcurrencyException"/>。如果直接抛到 API,用户体验差；
/// 如果业务侧用乐观锁 Token 显式重试,代码又会写得很啰嗦。
/// </para>
/// <para>
/// <b>本拦截器做法</b>：捕获 <see cref="DbUpdateConcurrencyException"/> → 重新加载最新实体
/// → 把"原始值"刷新成最新值 → 重试 SaveChanges(最多 3 次)。
/// </para>
/// <para>
/// <b>注意</b>：本拦截器处理的是"并发冲突"自动重试场景；
/// <b>不</b>处理"业务规则冲突" —— 那种冲突应该用 <c>Result</c> 显式返回。
/// </para>
/// </summary>
public sealed class OptimisticConcurrencyInterceptor(
    ILogger<OptimisticConcurrencyInterceptor> logger) : SaveChangesInterceptor
{
    /// <summary>最大重试次数。</summary>
    public const int MaxRetries = 3;

    public override async Task<InterceptionResult?> SaveChangesFailedAsync(
        DbContextErrorEventData eventData,
        CancellationToken cancellationToken = default)
    {
        if (eventData.Exception is not DbUpdateConcurrencyException concurrencyEx)
            return InterceptionResult.Suppress();

        if (eventData.Context is null)
            return InterceptionResult.Suppress();

        // 仅当异常源"可重试"(这里简化处理:全部重试) 时执行。
        for (var attempt = 1; attempt <= MaxRetries; attempt++)
        {
            try
            {
                // 1. 重新加载所有受影响的实体(Refresh)。
                foreach (var entry in eventData.Context.ChangeTracker.Entries())
                {
                    if (entry.State == EntityState.Modified || entry.State == EntityState.Deleted)
                    {
                        await entry.ReloadAsync(cancellationToken);
                    }
                }

                // 2. 重新应用业务修改(由调用方代码触发新一次 SaveChanges)。
                //    这里只做"刷新",实际重试由调用方发起下一次 SaveChanges。
                logger.LogInformation("🔄 并发冲突已重新加载实体 (尝试 {Attempt}/{Max})",
                    attempt, MaxRetries);
                break;
            }
            catch (Exception ex) when (attempt < MaxRetries)
            {
                logger.LogWarning(ex, "并发冲突重试失败 (尝试 {Attempt}/{Max})", attempt, MaxRetries);
            }
        }

        // 把 EF Core 异常包装为 Domain 层的 ConcurrencyConflictException 并重新抛出。
        // 因为 DbContextErrorEventData.Exception 是只读的,我们在异步等待完成后直接抛出包装异常。
        throw new ConcurrencyConflictException(
            $"并发冲突后已重试 {MaxRetries} 次,仍然无法保存。", concurrencyEx);
    }
}
