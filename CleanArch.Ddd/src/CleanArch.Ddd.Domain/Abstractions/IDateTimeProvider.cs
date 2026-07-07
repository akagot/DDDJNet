namespace CleanArch.Ddd.Domain.Abstractions;

/// <summary>
/// 时间抽象。让领域逻辑可在测试中控制时间。
/// 领域层不应直接 DateTime.UtcNow，而是通过此抽象获取时间。
/// </summary>
public interface IDateTimeProvider
{
    DateTimeOffset UtcNow { get; }
}

/// <summary>
/// 当前用户抽象。用于审计、授权、领域规则中的归属判断。
/// </summary>
public interface ICurrentUser
{
    string? Id { get; }

    string? UserName { get; }

    bool IsAuthenticated { get; }

    bool IsInRole(string role);
}

/// <summary>
/// 当前用户的 setter，由 Web 层（认证中间件）实现，并设置到作用域。
/// </summary>
public interface ICurrentUserSetter
{
    void SetUser(string? userId, string? userName);
}

/// <summary>
/// 领域事件派发器抽象。领域服务需要派发事件时可注入此接口，
/// 避免在领域层硬依赖 MediatR。
/// </summary>
public interface IDomainEventDispatcher
{
    Task DispatchAsync(IEnumerable<SeedWork.IDomainEvent> events, CancellationToken cancellationToken = default);
}
