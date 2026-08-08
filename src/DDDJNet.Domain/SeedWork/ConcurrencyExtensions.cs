using DDDJNet.Shared.Common;

namespace DDDJNet.Domain.SeedWork;

/// <summary>
/// 乐观并发控制(Optimistic Concurrency)扩展方法,基于 EF Core 的 <c>RowVersion</c> / <c>xmin</c> 列。
/// <para>
/// 每次 SaveChanges 时,EF Core 会把当前 RowVersion 一并写入 SQL 的 WHERE 条件;
/// 如果期间别人也改过同一行,数据库返回 0 行受影响,EF Core 抛 <c>DbUpdateConcurrencyException</c>。</para>
/// <para>
/// 本扩展提供了"用聚合根业务方法自动处理冲突重试"的样板封装。
/// <b>为保持 Domain 层零基础设施依赖,使用 <see cref="ConcurrencyConflictException"/>
/// 作为统一冲突异常</b>——基础设施层(<c>OptimisticConcurrencyInterceptor</c>)在捕获
/// <c>DbUpdateConcurrencyException</c> 后会包装为该类型再向上抛出。</para>
/// </summary>
public static class ConcurrencyExtensions
{
    /// <summary>
    /// 乐观并发执行的封装。冲突时,会用 <paramref name="retryAction"/> 重新加载 + 重试,最多 <paramref name="maxRetries"/> 次。
    /// </summary>
    /// <typeparam name="T">聚合根类型。</typeparam>
    /// <param name="operation">具体的业务操作(修改聚合根)。</param>
    /// <param name="retryAction">冲突后重试前可选的回调(例如重新读取最新数据)。</param>
    /// <param name="maxRetries">最大重试次数,默认 3。</param>
    public static async Task<Result<T>> ExecuteWithOptimisticConcurrency<T>(
        Func<Task<Result<T>>> operation,
        Func<Exception, Task<T?>>? retryAction = null,
        int maxRetries = 3)
    {
        Guard.AgainstNull(operation);
        Guard.AgainstNegative(maxRetries);

        var attempt = 0;
        while (true)
        {
            try
            {
                return await operation();
            }
            catch (ConcurrencyConflictException ex)
            {
                attempt++;
                if (attempt > maxRetries)
                    return Error.Conflict(
                        "concurrency.exhausted",
                        $"并发冲突超过最大重试次数({maxRetries})。");

                if (retryAction is not null)
                    await retryAction(ex);
            }
        }
    }
}

/// <summary>
/// 统一的乐观并发冲突异常(由基础设施层在捕获 <c>DbUpdateConcurrencyException</c> 后包装抛出)。
/// <para>使用此抽象避免 Domain 层依赖 EF Core 命名空间。</para>
/// </summary>
public sealed class ConcurrencyConflictException : Exception
{
    public ConcurrencyConflictException(string message) : base(message) { }
    public ConcurrencyConflictException(string message, Exception inner) : base(message, inner) { }
}
