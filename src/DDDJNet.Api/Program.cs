using Asp.Versioning;
using Asp.Versioning.Builder;
using DDDJNet.Api.Common;
using DDDJNet.Api.Endpoints;
using DDDJNet.Application;
using DDDJNet.Domain.SeedWork;
using DDDJNet.Infrastructure;
using DDDJNet.Infrastructure.Persistence;
using DDDJNet.ServiceDefaults;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Serilog;

// ──────────────────────────────────────────────────────────────
//  DDDJNet —— 基于 .NET 10 的 DDD 领域驱动设计服务端框架
//  启动入口：所有层的组装都在这里"一句话注册"，干净利落。
// ──────────────────────────────────────────────────────────────

var builder = WebApplication.CreateBuilder(args);

// 1. 一键接入 DDDJNet 服务默认值：OpenTelemetry + 健康检查 + 服务发现 + 弹性 HTTP。
builder.AddDDDJNetServiceDefaults();

// 2. Serilog 结构化日志（与 OTel 关联，自动带 TraceId）。
builder.Host.UseSerilog((ctx, cfg) => cfg
    .ReadFrom.Configuration(ctx.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console());

// 3. 注册各层服务——延续 Furion 式"一句话注册"的极简理念。
builder.Services.AddApplication();           // 应用层：MediatR + FluentValidation + Mapster + 管道行为
builder.Services.AddInfrastructure(builder.Configuration);  // 基础设施层：EF Core + 仓储 + 拦截器

// 4. 注册多租户解析器 + 租户上下文（按需启用）。
builder.Services.AddSingleton<ITenantContext, AsyncLocalTenantContext>();
builder.Services.AddSingleton<ITenantResolver>(_ =>
    new HeaderTenantResolver(TenantResolutionStrategy.All));

// 5. API 版本控制（URL 段版本：/api/v1/...）。
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
    // URL 段读取器优化性能（AV0015 建议）。
    options.ApiVersionReader = new UrlSegmentApiVersionReader();
}).AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    // 每个版本独立文档（AV0029/AV0030 建议）。
    options.SubstituteApiVersionInUrl = true;
});

// 6. 限流：三档策略(Global / Anonymous / Write) + 配置。
builder.Services.AddDDDJNetRateLimiting();

// 7. OpenAPI 文档 + Scalar UI（比 Swagger UI 更现代漂亮）。
builder.Services.AddOpenApi();

// 8. 控制器发现 + 端点需要的少量 MVC 服务（Minimal API 本身够用，这里为 [FromBody] 等绑定兜底）。
builder.Services.AddEndpointsApiExplorer();

// 9. 安全：CORS 配置（生产环境必须限制允许的源）。
// 开发期允许任意来源方便调试；生产环境通过配置文件覆盖为具体域名。
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        var allowedOrigins = builder.Configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>();

        if (allowedOrigins is { Length: > 0 } && allowedOrigins.Any(o => !string.IsNullOrWhiteSpace(o)))
        {
            policy.WithOrigins(allowedOrigins)
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        }
        else if (builder.Environment.IsDevelopment())
        {
            // 开发期放开，方便本地前端调试。
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        }
        // 生产环境无配置 → 默认拒绝所有跨域请求（白名单模式最安全）。
    });
});

var app = builder.Build();

// ──────────────────────── 安全中间件管道 ────────────────────────

// (HSTS) 强制浏览器只通过 HTTPS 访问，防止协议降级攻击。
// 仅在生产环境启用（开发环境使用自签证书，HSTS 会导致浏览器报错）。
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

// (HTTPS 重定向) 自动把 HTTP 请求重定向到 HTTPS。
app.UseHttpsRedirection();

// (CORS) 放在路由之前确保跨域预检请求能被正确处理。
app.UseCors();

// ──────────────────────── DDDJNet 业务管道 ────────────────────────

// 多租户解析中间件：必须放在最前面,确保后续管道能读到租户上下文。
app.UseDDDJNetTenantResolution();

// 全局异常处理：必须放在管道最前面，兜住所有后续抛出的异常。
app.UseMiddleware<ExceptionHandlingMiddleware>();

// 安全响应头中间件：统一注入 X-Content-Type-Options、X-Frame-Options、
// Referrer-Policy、Content-Security-Policy（CSP 基础版，可按需扩展）。
app.Use(async (context, next) =>
{
    // 防止 MIME 类型嗅探（Nginx/CDN 通常也会设置，这里兜底）。
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    // 防止点击劫持：禁止页面被嵌入 iframe。
    context.Response.Headers["X-Frame-Options"] = "DENY";
    // 限制 Referer 泄露：只同源发送。
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    // 基础 CSP：允许内联样式（Scalar/OpenAPI 文档需要），禁止 eval 和远程脚本。
    context.Response.Headers["Content-Security-Policy"] =
        "default-src 'self'; " +
        "script-src 'self' 'unsafe-inline'; " +
        "style-src 'self' 'unsafe-inline'; " +
        "img-src 'self' data:; " +
        "connect-src 'self'; " +
        "frame-ancestors 'none'";

    await next();
});

// 暴露 Aspire 风格的两个健康检查端点。
app.MapDDDJNetDefaultEndpoints();

// 开发环境挂载 OpenAPI 文档与 Scalar API 文档界面。
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // 暴露 /openapi/v1.json
    // Scalar：访问 /scalar 即可看到漂亮的交互式 API 文档。
    app.MapScalarApiReference("/scalar");
}

// 自动迁移数据库（开发期友好；生产环境建议用脚本/EF Bundle 在部署阶段执行）。
if (builder.Configuration.GetValue("Database:AutoMigrate", defaultValue: false))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();
}

// 自动发现并注册所有 IEndpointModule 实现（推荐模式,新模块只需实现接口）。
//     同时保留直接调用以保持向后兼容。
app.MapDDDJNetModules();
app.MapOrderEndpoints();
app.MapProductEndpoints();
app.MapCustomerEndpoints();
app.MapInventoryEndpoints();
app.MapCouponEndpoints();

app.Run();

/// <summary>测试可见的 Program 类型。</summary>
public partial class Program { }
