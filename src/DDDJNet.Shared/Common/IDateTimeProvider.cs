namespace DDDJNet.Shared.Common;

/// <summary>
/// 时间提供者抽象。别小看它——直接用 <c>DateTime.UtcNow</c> 会让代码"看时间"这件事变得无法测试。
/// 注入这个接口后，单元测试可以伪造时间，保证时间相关逻辑可重复、可断言。
/// <para>
/// .NET 8+ 内置的 <see cref="TimeProvider"/> 是更现代的选择，本接口为兼容老代码保留；
/// 新代码优先用 <c>TimeProvider.System.GetUtcNow()</c>，可与 FakeTimeProvider（Microsoft.Extensions.TimeProvider.Testing）无缝集成。</para>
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

/// <summary>
/// 基于 <see cref="TimeProvider"/> 的实现 —— 兼容 .NET 8+ 的现代时间抽象。
/// 推荐在新代码中注册 <c>services.AddSingleton(TimeProvider.System);</c>，
/// 然后通过构造函数注入 <see cref="TimeProvider"/>，这是 .NET 官方推荐做法。
/// </summary>
public sealed class TimeProviderDateTimeProvider(TimeProvider timeProvider) : IDateTimeProvider
{
    public DateTime UtcNow => timeProvider.GetUtcNow().UtcDateTime;
}
