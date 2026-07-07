namespace CleanArch.Ddd.Application.Common;

/// <summary>
/// 应用层异常基类。携带可对外暴露的错误码与 HTTP 状态码提示。
/// </summary>
public class ApplicationException : Exception
{
    public string Code { get; }

    public int StatusCode { get; }

    public ApplicationException(string message, string code = "APPLICATION_ERROR", int statusCode = 400)
        : base(message)
    {
        Code = code;
        StatusCode = statusCode;
    }

    public ApplicationException(string message, Exception innerException, string code = "APPLICATION_ERROR", int statusCode = 400)
        : base(message, innerException)
    {
        Code = code;
        StatusCode = statusCode;
    }
}

/// <summary>
/// 资源未找到。
/// </summary>
public sealed class NotFoundException : ApplicationException
{
    public NotFoundException(string resourceName, object key)
        : base($"资源 {resourceName} (键 {key}) 不存在", "NOT_FOUND", 404)
    {
    }
}

/// <summary>
/// 业务冲突（如 SKU 重复）。
/// </summary>
public sealed class ConflictException : ApplicationException
{
    public ConflictException(string message)
        : base(message, "CONFLICT", 409)
    {
    }
}

/// <summary>
/// 未授权。
/// </summary>
public sealed class UnauthorizedException : ApplicationException
{
    public UnauthorizedException(string message = "未授权")
        : base(message, "UNAUTHORIZED", 401)
    {
    }
}

/// <summary>
/// 禁止访问。
/// </summary>
public sealed class ForbiddenException : ApplicationException
{
    public ForbiddenException(string message = "禁止访问")
        : base(message, "FORBIDDEN", 403)
    {
    }
}
