using System.Net;
using System.Text.Json;
using DDDJNet.Application.Common.Exceptions;
using DDDJNet.Shared.Common;
using Microsoft.AspNetCore.Http;

namespace DDDJNet.Api.Common;

/// <summary>
/// 全局异常处理中间件。把所有异常统一转成结构化的 JSON 错误响应，
/// 让前端拿到格式一致、可编程处理的错误对象，而不是一团乱的堆栈。
/// </summary>
public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (AppException ex)
        {
            // 已知的业务异常（含 ValidationException/NotFoundException/ConflictException 等）：用携带的状态码响应。
            await WriteErrorAsync(context, ex.StatusCode, ex.Code, ex.Message);
        }
        catch (Exception ex)
        {
            // 未知异常：一律 500，绝不把内部堆栈泄露给外部。
            _logger.LogError(ex, "未处理异常");
            await WriteErrorAsync(context, 500, "internal_error", "服务器开小差了，请稍后再试。");
        }
    }

    private static async Task WriteErrorAsync(HttpContext context, int statusCode, string code, string message)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json; charset=utf-8";

        var payload = new ErrorResponse(code, message, statusCode);
        var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        });

        await context.Response.WriteAsync(json);
    }
}

/// <summary>统一错误响应体。</summary>
/// <param name="Code">错误码。</param>
/// <param name="Message">错误描述。</param>
/// <param name="StatusCode">HTTP 状态码。</param>
public sealed record ErrorResponse(string Code, string Message, int StatusCode);
