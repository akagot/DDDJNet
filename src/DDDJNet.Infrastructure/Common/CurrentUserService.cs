using System.Security.Claims;
using DDDJNet.Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;

namespace DDDJNet.Infrastructure.Common;

/// <summary>
/// 当前用户服务实现。从 <c>HttpContext.User</c> 读取用户信息。
/// 通过 <c>IHttpContextAccessor</c> 间接访问，避免 Infrastructure 直接耦合 HttpContext。
/// </summary>
public sealed class CurrentUserService : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor) =>
        _httpContextAccessor = httpContextAccessor;

    /// <inheritdoc/>
    public string? Id => _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

    /// <inheritdoc/>
    public bool IsAuthenticated =>
        _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated == true;
}
