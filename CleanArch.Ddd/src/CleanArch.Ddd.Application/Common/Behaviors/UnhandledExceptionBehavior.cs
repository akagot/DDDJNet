namespace CleanArch.Ddd.Application.Common.Behaviors;

/// <summary>
/// MediatR 管道行为：未处理异常捕获 + 日志记录。
/// </summary>
public sealed class UnhandledExceptionBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<UnhandledExceptionBehavior<TRequest, TResponse>> _logger;

    public UnhandledExceptionBehavior(ILogger<UnhandledExceptionBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        try
        {
            return await next().ConfigureAwait(false);
        }
        catch (Application.Common.ApplicationException)
        {
            // 应用层异常由专门的 Behavior 处理，这里直接抛出
            throw;
        }
        catch (Domain.SeedWork.DomainException)
        {
            // 领域异常同样透传
            throw;
        }
        catch (Exception ex)
        {
            var requestName = typeof(TRequest).Name;
            _logger.LogError(ex, "未处理异常：请求 {RequestName} {@Request}", requestName, request);
            throw;
        }
    }
}
