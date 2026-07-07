using CleanArch.Ddd.Application.Common;
using CleanArch.Ddd.Domain.SeedWork;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Text.Json;

namespace CleanArch.Ddd.Web.Api.Middleware;

/// <summary>
/// 全局异常处理中间件。
/// 将领域异常、应用异常、ValidationException、未捕获异常统一转换为 ProblemDetails JSON 响应。
/// </summary>
public sealed class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger,
        IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await WriteExceptionAsync(context, ex);
        }
    }

    private async Task WriteExceptionAsync(HttpContext context, Exception ex)
    {
        var (status, title, code, detail) = Map(ex);

        if (status >= 500)
        {
            _logger.LogError(ex, "未处理异常：{Message}", ex.Message);
        }
        else
        {
            _logger.LogWarning(ex, "业务异常：{Code} - {Message}", code, ex.Message);
        }

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = status;

        var problem = new ProblemDetails
        {
            Type = $"https://httpstatuses.io/{status}",
            Title = title,
            Status = status,
            Detail = _env.IsDevelopment() ? ex.ToString() : detail,
            Instance = context.Request.Path
        };
        problem.Extensions["code"] = code;
        problem.Extensions["traceId"] = context.TraceIdentifier;

        // FluentValidation 异常附带字段错误
        if (ex is ValidationException validationEx)
        {
            problem.Extensions["errors"] = validationEx.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
        }

        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web) { WriteIndented = false };
        await context.Response.WriteAsync(JsonSerializer.Serialize(problem, options));
    }

    private static (int status, string title, string code, string detail) Map(Exception ex) => ex switch
    {
        ValidationException ve => (400, "请求参数校验失败", "VALIDATION_FAILED", string.Join("; ", ve.Errors.Select(e => e.ErrorMessage))),
        DomainException de => (400, "领域规则违反", de.Code, de.Message),
        NotFoundException nf => (404, "资源不存在", nf.Code, nf.Message),
        ConflictException ce => (409, "业务冲突", ce.Code, ce.Message),
        UnauthorizedException ue => (401, "未授权", ue.Code, ue.Message),
        ForbiddenException fe => (403, "禁止访问", fe.Code, fe.Message),
        CleanArch.Ddd.Application.Common.ApplicationException ae => (ae.StatusCode, "应用异常", ae.Code, ae.Message),
        _ => (500, "服务器内部错误", "INTERNAL_ERROR", "服务遇到未知错误，请联系管理员")
    };
}
