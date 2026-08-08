using System.Diagnostics;

namespace DDDJNet.Infrastructure.Observability;

/// <summary>
/// DDDJNet 内部的 <see cref="ActivitySource"/>，所有自定义 Span / 指标都从这里发。
/// <para>
/// 与 OpenTelemetry 集成后会自动上报到 Jaeger / Tempo / Aspire Dashboard 等后端。
/// </para>
/// </summary>
public static class DDDJNetTelemetry
{
    /// <summary>ActivitySource 名称，OTel 注入端按此过滤。</summary>
    public const string SourceName = "DDDJNet";

    /// <summary>DDDJNet 框架内部 ActivitySource。</summary>
    public static readonly ActivitySource ActivitySource = new(SourceName, "1.0.0");
}
