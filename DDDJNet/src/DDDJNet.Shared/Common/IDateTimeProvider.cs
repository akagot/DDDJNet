namespace DDDJNet.Shared.Common;

/// <summary>
/// 时间提供者抽象。别小看它——直接用 <c>DateTime.UtcNow</c> 会让代码"看时间"这件事变得无法测试。
/// 注入这个接口后，单元测试可以伪造时间，保证时间相关逻辑可重复、可断言。
/// </summary>
public interface IDateTimeProvider
{
    /// <summary>当前 UTC 时间（推荐统一用 UTC 存储，展示时再转时区）。</summary>
    DateTime UtcNow { get; }
}

/// <summary>
/// 生产环境默认实现，直接读系统时钟。
/// </summary>
public sealed class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
