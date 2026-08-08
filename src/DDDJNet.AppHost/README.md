// 在 .NET Aspire 13+ 中，AppHost 是用 `Aspire.AppHost.Sdk` 构建的。
// 引入以下包即可启用 AppHost 模板与 Aspire 资源声明。
// 详细说明见 docs/MICROSERVICES.md。

# Aspire AppHost

.NET Aspire 13+ 的 AppHost 项目，用于**声明式编排** DDDJNet 微服务及基础设施。

## 作用

- 用 C# 描述服务依赖：例如 Ordering 服务依赖 Postgres + RabbitMQ，Inventory 服务需要 Redis。
- `AppHost.Run()` 启动后，Aspire Dashboard 实时展示所有服务的日志、指标、链路追踪。
- 一键 `aspire publish` 输出 Docker Compose / Kubernetes / Azure 部署清单。

## 创建方式

```bash
# 安装 Aspire 模板（如果还没装）
dotnet new install Aspire.ProjectTemplates

# 在 src 目录下生成
cd src
dotnet new aspire-apphost -n DDDJNet.AppHost
cd DDDJNet.AppHost
dotnet add reference ../DDDJNet.Api/DDDJNet.Api.csproj
```

## 示例（AppHost.cs）

```csharp
var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .AddDatabase("dddjnet");

var rabbit = builder.AddRabbitMQ("rabbit")
    .WithManagementPlugin();

var orderingApi = builder.AddProject<Projects.DDDJNet_Api>("ordering-api")
    .WithReference(postgres)
    .WithReference(rabbit)
    .WithReplicas(2);

builder.Build().Run();
```

## 配合 ServiceDefaults

`DDDJNet.AppHost` 应与 `DDDJNet.ServiceDefaults` 一起使用：

- `ServiceDefaults`：OpenTelemetry + 健康检查 + 服务发现 + 弹性 HTTP（被每个业务服务引用）。
- `AppHost`：服务编排、资源依赖、配置注入（只引用 ServiceDefaults 与业务服务项目）。

## 参考

- [.NET Aspire 官方文档](https://learn.microsoft.com/dotnet/aspire/)
- [Aspire 13 发布说明](https://learn.microsoft.com/dotnet/aspire/whats-new/)
