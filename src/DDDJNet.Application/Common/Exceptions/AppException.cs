namespace DDDJNet.Application.Common.Exceptions;

/// <summary>
/// 应用层异常基类。携带错误码，API 层据此映射 HTTP 状态码与响应体。
/// </summary>
public abstract class AppException : Exception
{
    /// <summary>错误码，例如 "order.not_found"。</summary>
    public string Code { get; }

    /// <summary>HTTP 状态码（默认 400）。</summary>
    public int StatusCode { get; }

    protected AppException(string code, string message, int statusCode = 400) : base(message)
    {
        Code = code;
        StatusCode = statusCode;
    }
}

/// <summary>资源未找到异常，对应 404。</summary>
public sealed class NotFoundException(string code, string message)
    : AppException(code, message, 404);

/// <summary>业务冲突异常（状态机非法跳转、并发冲突等），对应 409。</summary>
public sealed class ConflictException(string code, string message)
    : AppException(code, message, 409);

/// <summary>校验异常，对应 400。</summary>
public sealed class ValidationException(string code, string message)
    : AppException(code, message, 400);

/// <summary>未授权异常，对应 401。</summary>
public sealed class UnauthorizedException(string code, string message)
    : AppException(code, message, 401);
