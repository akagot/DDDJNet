namespace CleanArch.Ddd.Application.Common.Behaviors;

/// <summary>
/// MediatR 管道行为：日志记录。自动记录请求开始/结束。
/// </summary>
public sealed class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;
    private readonly ICurrentUser _currentUser;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger, ICurrentUser currentUser)
    {
        _logger = logger;
        _currentUser = currentUser;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var userId = _currentUser.Id ?? "anonymous";

        _logger.LogInformation("处理请求 {RequestName}，用户 {UserId}，参数 {@Request}", requestName, userId, request);

        var response = await next().ConfigureAwait(false);

        _logger.LogInformation("请求 {RequestName} 完成，用户 {UserId}", requestName, userId);

        return response;
    }
}
