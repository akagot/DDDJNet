using DDDJNet.Shared.Common;
using Microsoft.AspNetCore.Http;

namespace DDDJNet.Api.Common;

/// <summary>
/// 把领域层 <see cref="Result{T}"/> 转成 HTTP <see cref="IResult"/> 的统一扩展。
/// <para>
/// 所有 Minimal API 端点共用一份"错误映射逻辑",避免每个端点重复写 <c>error.Type switch { ... }</c>。</para>
/// <para>
/// 配合 RFC 7807 ProblemDetails,前端拿到的就是标准化错误体。</para>
/// </summary>
public static class ResultHttpExtensions
{
    /// <summary>成功 → 200 OK + 值,失败 → 对应 HTTP 状态码 + ProblemDetails 风格错误体。</summary>
    public static IResult ToHttpResult<T>(this Result<T> result) =>
        result.IsSuccess
            ? Results.Ok(result.Value)
            : result.Error.ToHttpResult();

    /// <summary>成功 → 201 Created,失败 → 错误响应。配合 <paramref name="uri"/> 构造 Location 头。</summary>
    public static IResult ToCreatedResult<T>(this Result<T> result, string uri) =>
        result.IsSuccess
            ? Results.Created(uri, result.Value)
            : result.Error.ToHttpResult();

    /// <summary>成功 → 204 No Content,失败 → 错误响应(常见于 PUT/POST 修改后无需回体)。</summary>
    public static IResult ToNoContentResult<T>(this Result<T> result) =>
        result.IsSuccess
            ? Results.NoContent()
            : result.Error.ToHttpResult();

    /// <summary>把 <see cref="Error"/> 映射到 ProblemDetails 风格 HTTP 响应。</summary>
    public static IResult ToHttpResult(this Error error)
    {
        var status = error.Type.ToHttpStatusCode();
        var body = new ProblemDetailsBody(
            Type: $"https://docs.dddjnet.com/errors/{error.Code}",
            Title: error.Code,
            Status: status,
            Detail: error.Description);
        return Results.Json(body, statusCode: status, contentType: "application/problem+json");
    }
}

/// <summary>
/// RFC 7807 ProblemDetails 风格错误响应体。
/// <para>
/// <see href="https://datatracker.ietf.org/doc/html/rfc7807">RFC 7807</see> 标准化了 HTTP API 的错误响应体,
/// 前端 / 客户端只需要解析这一种结构。</para>
/// </summary>
public sealed record ProblemDetailsBody(
    string Type,
    string Title,
    int Status,
    string? Detail = null,
    string? Instance = null,
    Dictionary<string, object?>? Extensions = null);
