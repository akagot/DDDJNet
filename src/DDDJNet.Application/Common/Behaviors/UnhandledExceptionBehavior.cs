using MediatR;
using Microsoft.Extensions.Logging;

namespace DDDJNet.Application.Common.Behaviors;

/// <summary>
/// 未处理异常兜底管道：捕获 Handler 抛出的未知异常，记录详细日志后重新抛出。
/// 这样不会把原始堆栈直接漏给前端（API 层会把它转成 500 统一响应）。
/// </summary>
public sealed class UnhandledExceptionBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<UnhandledExceptionBehavior<TRequest, TResponse>> _logger;

    public UnhandledExceptionBehavior(ILogger<UnhandledExceptionBehavior<TRequest, TResponse>> logger) => _logger = logger;

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        try
        {
            return await next();
        }
        catch (Application.Common.Exceptions.AppException)
        {
            // 业务异常自己带语义，原样上抛，交给 API 层映射。
            throw;
        }
        catch (Exception ex)
        {
            var requestName = typeof(TRequest).Name;
            // 异常时也不记录请求体，避免敏感信息进入日志系统。
            _logger.LogError(ex, "请求 {RequestName} 发生未处理异常", requestName);
            throw;
        }
    }
}
