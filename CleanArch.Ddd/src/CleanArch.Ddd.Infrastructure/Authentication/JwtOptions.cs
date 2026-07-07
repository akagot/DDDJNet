namespace CleanArch.Ddd.Infrastructure.Authentication;

/// <summary>
/// JWT 配置项。从 appsettings 的 "Jwt" 节绑定。
/// </summary>
public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; init; } = "CleanArch.Ddd";

    public string Audience { get; init; } = "CleanArch.Ddd.Clients";

    /// <summary>对称签名密钥，至少 32 字符。生产环境应通过环境变量注入。</summary>
    public string SigningKey { get; init; } = "CHANGE_ME_TO_AT_LEAST_32_CHARACTERS_LONG_KEY_2024";

    /// <summary>Access Token 过期时间（分钟）。</summary>
    public int AccessTokenMinutes { get; init; } = 60;

    /// <summary>Refresh Token 过期时间（天）。</summary>
    public int RefreshTokenDays { get; init; } = 7;
}

/// <summary>
/// Access Token 内容。
/// </summary>
public sealed record AccessTokenResult(string Token, DateTimeOffset ExpiresAt, string TokenType = "Bearer");
