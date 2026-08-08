using Asp.Versioning;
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
}).AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
});

// 6. 限流：三档策略(Global / Anonymous / Write) + 配置。
builder.Services.AddDDDJNetRateLimiting();

// 7. OpenAPI 文档 + Scalar UI（比 Swagger UI 更现代漂亮）。
builder.Services.AddOpenApi();

// 8. 控制器发现 + 端点需要的少量 MVC 服务（Minimal API 本身够用，这里为 [FromBody] 等绑定兜底）。
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// 9. 多租户解析中间件：必须放在最前面,确保后续管道能读到租户上下文。
app.UseDDDJNetTenantResolution();

// 10. 全局异常处理：必须放在管道最前面，兜住所有后续抛出的异常。
app.UseMiddleware<ExceptionHandlingMiddleware>();

// 11. 暴露 Aspire 风格的两个健康检查端点。
app.MapDDDJNetDefaultEndpoints();

// 12. 开发环境挂载 OpenAPI 文档与 Scalar API 文档界面。
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // 暴露 /openapi/v1.json
    // Scalar：访问 /scalar 即可看到漂亮的交互式 API 文档。
    app.MapScalarApiReference("/scalar");
}

// 13. 自动迁移数据库（开发期友好；生产环境建议用脚本/EF Bundle 在部署阶段执行）。
if (builder.Configuration.GetValue("Database:AutoMigrate", defaultValue: false))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();
}

// 14. 自动发现并注册所有 IEndpointModule 实现（推荐模式,新模块只需实现接口）。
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
