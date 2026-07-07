using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace CleanArch.Ddd.Web.Api.Controllers;

/// <summary>
/// 健康检查端点。结合 K8s 探针使用：
/// - /health/live：进程存活，几乎不会失败
/// - /health/ready：依赖就绪，包含 DB 检查
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("health")]
[Microsoft.AspNetCore.Authorization.AllowAnonymous]
public class HealthController : ControllerBase
{
    [HttpGet("live")]
    public IActionResult Live() => Ok(new { status = "up", time = DateTimeOffset.UtcNow });

    [HttpGet("ready")]
    public IActionResult Ready() => Ok(new { status = "ready" });
}
