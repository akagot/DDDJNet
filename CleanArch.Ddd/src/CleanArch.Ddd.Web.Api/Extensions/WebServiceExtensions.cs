using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace CleanArch.Ddd.Web.Api.Extensions;

/// <summary>
/// Web 层服务注册：API 版本、Swagger、问题详情、CORS、速率限制等。
/// </summary>
public static class WebServiceExtensions
{
    public static IServiceCollection AddWebServices(this IServiceCollection services)
    {
        // API 版本管理
        services.AddApiVersioning(options =>
        {
            options.DefaultApiVersion = new ApiVersion(1, 0);
            options.AssumeDefaultVersionWhenUnspecified = true;
            options.ReportApiVersions = true;
            options.ApiVersionReader = ApiVersionReader.Combine(
                new UrlSegmentApiVersionReader(),
                new QueryStringApiVersionReader("api-version"),
                new HeaderApiVersionReader("X-Version"),
                new MediaTypeApiVersionReader("x-api-version"));
        }).AddApiExplorer(options =>
        {
            options.GroupNameFormat = "'v'VVV";
            options.SubstituteApiVersionInUrl = true;
        });

        // 控制器 + 问题详情
        services.AddControllers()
            .ConfigureApiBehaviorOptions(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errors = context.ModelState
                        .Where(kv => kv.Value?.Errors.Count > 0)
                        .SelectMany(kv => kv.Value!.Errors.Select(e => new
                        {
                            Field = kv.Key,
                            Message = e.ErrorMessage
                        }));

                    var problem = new ProblemDetails
                    {
                        Type = "https://httpstatuses.io/400",
                        Title = "请求参数校验失败",
                        Status = StatusCodes.Status400BadRequest,
                        Detail = "请检查请求体字段",
                        Instance = context.HttpContext.Request.Path
                    };
                    problem.Extensions["errors"] = errors.ToList();
                    problem.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
                    return new BadRequestObjectResult(problem);
                };
            });

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "CleanArch.Ddd API",
                Version = "v1",
                Description = "基于 DDD + Clean Architecture 的 .NET 9 服务端"
            });

            // JWT Bearer 认证
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Description = "JWT Bearer Token。示例：Bearer {token}",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer"
            });
            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                    },
                    Array.Empty<string>()
                }
            });

            options.OperationFilter<ApiVersionOperationFilter>();
        });

        // CORS：开发环境允许任意来源
        services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
                policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
        });

        // 速率限制（.NET 7+ 内置）
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddFixedWindowLimiter("fixed", opt =>
            {
                opt.PermitLimit = 100;
                opt.Window = TimeSpan.FromMinutes(1);
                opt.QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst;
                opt.QueueLimit = 10;
            });
        });

        return services;
    }
}

/// <summary>
/// Swagger 操作过滤器：在 OperationId 中追加 API 版本号，避免不同版本接口 OperationId 冲突。
/// </summary>
internal sealed class ApiVersionOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var apiVersionMetadata = context.ApiDescription.ActionDescriptor.EndpointMetadata
            .OfType<Asp.Versioning.ApiVersionMetadata>()
            .FirstOrDefault();

        if (apiVersionMetadata is null)
        {
            return;
        }

        // 通过 ApiDescription 的 GroupName 取得版本号（ApiExplorer 配置为 'v'VVV 格式）
        var groupName = context.ApiDescription.GroupName;
        if (string.IsNullOrEmpty(groupName))
        {
            return;
        }

        context.ApiDescription.ActionDescriptor.RouteValues.TryGetValue("action", out var action);
        operation.OperationId = $"{action ?? "action"}_{groupName}";
    }
}
