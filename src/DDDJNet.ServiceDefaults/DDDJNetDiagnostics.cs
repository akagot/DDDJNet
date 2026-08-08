namespace DDDJNet.ServiceDefaults;

/// <summary>
/// DDDJNet 框架内置的 <see cref="System.Diagnostics.ActivitySource"/>，
/// 业务代码想"埋点"时直接用：<c>using var span = DDDJNetDiagnostics.ActivitySource.StartActivity("下单");</c>。
/// 配合 ServiceDefaults 里的 OpenTelemetry 配置即可自动采集 + 导出。
/// </summary>
public static class DDDJNetDiagnostics
{
    /// <summary>DDDJNet 业务埋点的源名（ServiceDefaults 已订阅 DDDJNet.*）。</summary>
    public const string SourceName = "DDDJNet.Application";

    /// <summary>DDDJNet ActivitySource 实例。始终复用，不要 new。</summary>
    public static readonly System.Diagnostics.ActivitySource ActivitySource = new(SourceName, "1.0.0");
}
