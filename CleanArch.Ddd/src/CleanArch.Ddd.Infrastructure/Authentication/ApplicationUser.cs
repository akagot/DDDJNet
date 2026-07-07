using Microsoft.AspNetCore.Identity;

namespace CleanArch.Ddd.Infrastructure.Authentication;

/// <summary>
/// 应用用户。可对接 ASP.NET Core Identity。
/// 这里使用简化模型，省略 Identity 框架的完整功能，仅演示 DDD 与 Identity 协作。
/// </summary>
public sealed class ApplicationUser : IdentityUser<string>
{
    public ApplicationUser()
    {
        Id = Guid.NewGuid().ToString("N");
    }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? LastLoginAt { get; set; }

    public string? DisplayName { get; set; }
}

/// <summary>
/// 应用角色。
/// </summary>
public sealed class ApplicationRole : IdentityRole<string>
{
    public ApplicationRole()
    {
        Id = Guid.NewGuid().ToString("N");
    }

    public ApplicationRole(string roleName) : base(roleName)
    {
        Id = Guid.NewGuid().ToString("N");
    }

    public string? Description { get; set; }
}
