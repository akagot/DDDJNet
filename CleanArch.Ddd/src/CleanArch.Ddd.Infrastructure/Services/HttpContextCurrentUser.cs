using CleanArch.Ddd.Domain.Abstractions;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace CleanArch.Ddd.Infrastructure.Services;

/// <summary>
/// 基于当前 HTTP 上下文的用户身份实现。
/// 由 JWT 中间件填充 ClaimsPrincipal，本类负责读取。
/// </summary>
internal sealed class HttpContextCurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpContextCurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

    public string? Id => User?.FindFirstValue(ClaimTypes.NameIdentifier)
                         ?? User?.FindFirstValue("sub");

    public string? UserName => User?.FindFirstValue(ClaimTypes.Name)
                                ?? User?.FindFirstValue("name")
                                ?? User?.Identity?.Name;

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;

    public bool IsInRole(string role) => User?.IsInRole(role) ?? false;
}

/// <summary>
/// 当前用户设置器。用于在测试或后台任务中显式覆盖当前用户。
/// 通过 AsyncLocal 实现作用域内一致。
/// </summary>
internal sealed class CurrentUserSetter : ICurrentUserSetter
{
    private static readonly AsyncLocal<(string? UserId, string? UserName)?> _current = new();

    public void SetUser(string? userId, string? userName)
    {
        _current.Value = (userId, userName);
    }

    public static (string? UserId, string? UserName)? Current => _current.Value;
}
