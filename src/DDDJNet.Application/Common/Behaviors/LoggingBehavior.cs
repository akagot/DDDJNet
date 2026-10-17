using MediatR;
using Microsoft.Extensions.Logging;

namespace DDDJNet.Application.Common.Behaviors;

/// <summary>
/// 日志管道行为：自动记录每个请求的开始/结束、耗时与异常。
/// 不用在每个 Handler 里手写日志——横切关注点就该用管道统一处理。
/// </summary>
public sealed class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger) => _logger = logger;

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;

        // 只记录请求类型名，不记录完整请求体（可能包含邮箱、地址等敏感数据）。
        // 如需调试请求详情，可在 Handler 内部用 Debug 级别按需记录。
        _logger.LogInformation("处理请求 {RequestName}", requestName);
        var sw = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            var response = await next();
            sw.Stop();
            _logger.LogInformation("请求 {RequestName} 完成，耗时 {ElapsedMilliseconds}ms", requestName, sw.ElapsedMilliseconds);
            return response;
        }
        catch (Exception ex)
        {
            sw.Stop();
            _logger.LogError(ex, "请求 {RequestName} 失败，耗时 {ElapsedMilliseconds}ms", requestName, sw.ElapsedMilliseconds);
            throw;
        }
    }
}
