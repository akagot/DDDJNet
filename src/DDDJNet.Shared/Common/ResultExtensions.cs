using System.Net;

namespace DDDJNet.Shared.Common;

/// <summary>
/// Result 与 HTTP / ProblemDetails 之间的桥接扩展。
/// <para>
/// 配合 <c>ExceptionHandlingMiddleware</c> 或 Minimal API 的 <c>IResult</c> 返回:
/// 业务失败 → 自动转 <c>application/problem+json</c> (RFC 7807) + 对应 HTTP 状态码。</para>
/// </summary>
public static class ResultExtensions
{
    /// <summary>
    /// 把 <see cref="ErrorType"/> 映射到 HTTP 状态码。
    /// </summary>
    public static int ToHttpStatusCode(this ErrorType type) => type switch
    {
        ErrorType.None => (int)HttpStatusCode.OK,
        ErrorType.Failure => (int)HttpStatusCode.BadRequest,
        ErrorType.Validation => (int)HttpStatusCode.BadRequest,
        ErrorType.NotFound => (int)HttpStatusCode.NotFound,
        ErrorType.Conflict => (int)HttpStatusCode.Conflict,
        ErrorType.Unauthorized => (int)HttpStatusCode.Unauthorized,
        ErrorType.Forbidden => (int)HttpStatusCode.Forbidden,
        _ => (int)HttpStatusCode.InternalServerError,
    };

    /// <summary>
    /// 构造符合 RFC 7807 的 <c>ProblemDetails</c> 字典(不依赖 AspNetCore,便于单元测试和共享)。
    /// </summary>
    public static IReadOnlyDictionary<string, object?> ToProblemDetails(this Error error) =>
        new Dictionary<string, object?>
        {
            ["type"] = $"https://docs.dddjnet.com/errors/{error.Code}",
            ["title"] = error.Code,
            ["status"] = error.Type.ToHttpStatusCode(),
            ["detail"] = error.Description,
        };
}
