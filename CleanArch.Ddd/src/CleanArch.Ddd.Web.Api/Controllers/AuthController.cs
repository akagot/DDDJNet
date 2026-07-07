using Asp.Versioning;
using CleanArch.Ddd.Application.Common;
using CleanArch.Ddd.Infrastructure.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CleanArch.Ddd.Web.Api.Controllers;

/// <summary>
/// 认证接口（示例）。
/// 实际生产应结合 ASP.NET Core Identity 或外部 IdP（OIDC）。
/// 这里仅演示签发 JWT 流程，方便联调。
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth")]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private readonly JwtTokenService _tokenService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(JwtTokenService tokenService, ILogger<AuthController> logger)
    {
        _tokenService = tokenService;
        _logger = logger;
    }

    /// <summary>
    /// 登录获取 Token（演示用，固定凭据）。
    /// </summary>
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        // ⚠ 仅演示：生产环境必须查 Identity 表 + 校验密码哈希
        if (request.UserName != "admin" || request.Password != "P@ssw0rd")
        {
            throw new UnauthorizedException("用户名或密码错误");
        }

        var token = _tokenService.Generate(
            userId: Guid.NewGuid().ToString("N"),
            userName: request.UserName,
            roles: ["Admin"]);

        return Ok(Result.Ok(new
        {
            token.Token,
            token.ExpiresAt,
            token.TokenType,
            refreshToken = _tokenService.GenerateRefreshToken()
        }));
    }
}

public sealed record LoginRequest(string UserName, string Password);
