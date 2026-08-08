// ──────────────────────────────────────────────────────────────
//  DDDJNet AppHost —— .NET Aspire 13 声明式服务编排入口
//  ──────────────────────────────────────────────────────────────
//  设计目标:
//   - 启动 F5 一键拉起 PostgreSQL + Redis + RabbitMQ + Seq + DDDJNet.Api + (可选) DDDJNet.McpServer
//   - 通过环境变量 (Aspire:UseDocker=true) 自动切换到 Docker 容器版
//   - 完整声明服务依赖、资源健康检查、Replica、HPA、Volumes
//   - 支持 `aspire publish` 一键生成 docker-compose / Kubernetes Manifest
//
//  启动方式:
//   - dotnet run --project src/DDDJNet.AppHost
//   - 浏览器自动打开 Aspire Dashboard (默认 http://localhost:15000)
//   - 也可以直接执行 aspire run (Aspire CLI 13+)
//
//  真实场景下的服务拓扑示例 (后续可按需开启):
//
//      ┌──────────┐         ┌────────────┐
//      │ Frontend │ ──HTTP─▶│  DDDJNet   │
//      │  (SPA)   │         │    Api     │ ──┐
//      └──────────┘         └────────────┘   │
//                                          ┌──▼─────────┐
//                                          │ PostgreSQL │
//                                          └────────────┘
//                                          ┌────────────┐
//                                          │   Redis    │ (HybridCache L2)
//                                          └────────────┘
//                                          ┌────────────┐
//                                          │  RabbitMQ  │ (Outbox 投递目标)
//                                          └────────────┘
//                                          ┌────────────┐
//                                          │    Seq     │ (日志聚合)
//                                          └────────────┘
//
//  编排涉及的 NuGet 包:
//   - Aspire.Hosting.AppHost       13.0.0  (核心)
//   - Aspire.Hosting.PostgreSQL    13.0.0  (AddPostgres / AddDatabase)
//   - Aspire.Hosting.Redis         13.0.0  (AddRedis / AddRedisCommander)
//   - Aspire.Hosting.RabbitMQ      13.0.0  (AddRabbitMQ / WithManagementPlugin)
//   - Aspire.Hosting.Seq           13.0.0  (AddSeq 日志聚合)
//   - Aspire.Hosting.Docker        13.0.0  (PublishAsDockerCompose)
// ──────────────────────────────────────────────────────────────

using Microsoft.Extensions.Hosting;

// 1. 创建 Aspire 分布式应用构建器。
var builder = DistributedApplication.CreateBuilder(args);

// ──────────────────────────────────────────────────────────────
//  2. 基础设施资源 (Infrastructure Resources)
// ──────────────────────────────────────────────────────────────

// 2.1 PostgreSQL 17 + 数据库 (outbox / inbox / 业务数据)
var postgres = builder.AddPostgres("postgres")
    .WithImage("postgres:17-alpine")
    .WithDataVolume()                          // 持久化数据卷
    .WithLifetime(ContainerLifetime.Persistent);

var dddjnetDb = postgres.AddDatabase("dddjnet");

// 2.2 Redis 7 (HybridCache L2 + Session)
var redis = builder.AddRedis("redis")
    .WithImage("redis:7-alpine")
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent)
    .WithRedisCommander();                     // 友好的 Web 管理界面

// 2.3 RabbitMQ 3.13 (OutboxProcessor 投递目标)
var rabbitmq = builder.AddRabbitMQ("rabbitmq")
    .WithImage("rabbitmq:3.13-management-alpine")
    .WithDataVolume()
    .WithManagementPlugin()                    // 15672 端口 Web 管理
    .WithLifetime(ContainerLifetime.Persistent);

// 2.4 Seq (结构化日志聚合)
var seq = builder.AddSeq("seq")
    .WithImage("datalust/seq:2024.3")
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);

// ──────────────────────────────────────────────────────────────
//  3. DDDJNet.Api 主服务
// ──────────────────────────────────────────────────────────────
var api = builder.AddProject<Projects.DDDJNet_Api>("api")
    .WithReference(dddjnetDb)                  // 注入连接字符串
    .WithReference(redis)                      // 注入 Redis 连接
    .WithReference(rabbitmq)                   // 注入 AMQP 连接
    .WithReference(seq)                        // 注入 Seq 日志端点
    .WithExternalHttpEndpoints()               // 暴露公网 HTTP (YARP 风格)
    .WithReplicas(builder.ExecutionContext.IsPublishMode ? 2 : 1)  // 生产模式 2 副本
    .WithEnvironment("OTEL_EXPORTER_OTLP_ENDPOINT", seq.GetEndpoint("seq"))
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", builder.Environment.EnvironmentName)
    // URL 打印: 启动后自动显示在 Dashboard 资源详情页
    .WithHttpHealthCheck("/health/ready")
    .WithHttpHealthCheck("/health/live");

// ──────────────────────────────────────────────────────────────
//  4. DDDJNet.McpServer (AI 桥接,可选启用)
//     启动后 Claude Desktop / Cursor / GitHub Copilot 可通过 stdio 调用
// ──────────────────────────────────────────────────────────────
var mcpServer = builder.AddProject<Projects.DDDJNet_McpServer>("mcp-server")
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", builder.Environment.EnvironmentName);

// ──────────────────────────────────────────────────────────────
//  5. 发布支持: aspire publish 一键生成 docker-compose / k8s manifest
//     Aspire 13 通过 `aspire do publish` 命令 + 项目模板自动生成 compose/k8s 资源,
//     这里仅在 IsPublishMode 下输出聚合配置 (publish manifest),具体 publisher 由 CLI 控制。
// ──────────────────────────────────────────────────────────────
// (Aspire 13 移除了内置 AddDockerComposePublisher 扩展;改为 CLI 命令 `aspire do publish` + 项目模板生成)

// ──────────────────────────────────────────────────────────────
//  6. 启动分布式应用
// ──────────────────────────────────────────────────────────────
builder.Build().Run();

#pragma warning disable CA1050 // 在顶级 Program 文件中声明类型
namespace DDDJNet.AppHost
{
    /// <summary>测试可见的 Program 类型,WebApplicationFactory 可通过 typeof(Program) 引用。</summary>
    public partial class Program;
}
#pragma warning restore CA1050
