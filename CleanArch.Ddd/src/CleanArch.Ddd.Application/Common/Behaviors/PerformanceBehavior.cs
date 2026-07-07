using System.Diagnostics;

namespace CleanArch.Ddd.Application.Common.Behaviors;

/// <summary>
/// MediatR 管道行为：性能日志。当请求处理超过阈值时输出警告日志。
/// </summary>
public sealed class PerformanceBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private const int WarningThresholdMs = 500;

    private readonly ILogger<PerformanceBehavior<TRequest, TResponse>> _logger;
    private readonly ICurrentUser _currentUser;

    public PerformanceBehavior(
        ILogger<PerformanceBehavior<TRequest, TResponse>> logger,
        ICurrentUser currentUser)
    {
        _logger = logger;
        _currentUser = currentUser;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            return await next().ConfigureAwait(false);
        }
        finally
        {
            sw.Stop();
            if (sw.ElapsedMilliseconds > WarningThresholdMs)
            {
                var requestName = typeof(TRequest).Name;
                _logger.LogWarning(
                    "性能告警：{RequestName} 耗时 {Elapsed}ms，用户 {User}",
                    requestName,
                    sw.ElapsedMilliseconds,
                    _currentUser.UserName ?? "anonymous");
            }
        }
    }
}
