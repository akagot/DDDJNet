namespace DDDJNet.Domain.SeedWork;

/// <summary>
/// 领域事件抽象基类，省去每个事件都要写 <c>OccurredOn</c> 的样板代码。
/// 默认用 <see cref="DateTime.UtcNow"/> 记录发生时间，测试时可覆盖。
/// </summary>
public abstract record DomainEvent : IDomainEvent
{
    /// <summary>事件发生时间（UTC）。</summary>
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}
