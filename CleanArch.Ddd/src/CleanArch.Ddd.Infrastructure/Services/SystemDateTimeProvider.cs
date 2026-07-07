using CleanArch.Ddd.Domain.Abstractions;

namespace CleanArch.Ddd.Infrastructure.Services;

/// <summary>
/// 系统 UTC 时间提供器。生产环境使用。
/// 测试中可替换为 FakeDateTimeProvider。
/// </summary>
internal sealed class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
