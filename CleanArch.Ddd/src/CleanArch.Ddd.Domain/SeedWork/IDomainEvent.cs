namespace CleanArch.Ddd.Domain.SeedWork;

/// <summary>
/// 标记接口：领域事件。
/// 领域层保持对任何框架零依赖，事件契约由应用层适配到 MediatR 等具体实现。
/// </summary>
public interface IDomainEvent
{
    /// <summary>
    /// 事件发生时间（UTC）。
    /// </summary>
    DateTimeOffset OccurredOn { get; }
}
