// ──────────────────────────────────────────────────────────────
//  DDDJNet MCP Server —— 把 Claude / Cursor / GitHub Copilot
//  变成"DDD 领域建模专家",直接生成符合 DDDJNet 规范的代码。
//  ──────────────────────────────────────────────────────────────
//  启动方式:
//    1. dotnet run --project src/DDDJNet.McpServer
//    2. 在 Claude Desktop 配置:
//         "mcpServers": {
//           "dddjnet": {
//             "command": "dotnet",
//             "args": ["run", "--project", "/path/to/DDDJNet/src/DDDJNet.McpServer"]
//           }
//         }
//    3. 在 Cursor 配置: Settings → MCP → Add → 填上面 command/args
//
//  内置工具(tools):
//    - generate_aggregate           一键生成 AggregateRoot 骨架
//    - generate_value_object        一键生成 ValueObject 骨架
//    - generate_domain_event        一键生成 DomainEvent 骨架
//    - generate_integration_event   一键生成 IntegrationEvent 骨架
//    - generate_specification       一键生成 Specification 骨架
//    - generate_unit_test           一键生成 xUnit 单元测试骨架
//    - explain_ddd_pattern          解释 DDD 战术模式(纯文字)
//
//  所有工具都用字符串模板渲染,无需 Roslyn 编译;AOT 友好。
// ──────────────────────────────────────────────────────────────

using DDDJNet.McpServer.Tools;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;

var builder = Host.CreateApplicationBuilder(args);

// 配置 Logging,只写 stderr 避免污染 stdio (MCP 协议要求)。
builder.Logging.AddConsole(consoleLogOptions =>
{
    consoleLogOptions.LogToStandardErrorThreshold = LogLevel.Trace;
});

// 注册 MCP Server,挂载所有 DDD 工具。
builder.Services
    .AddMcpServer(options =>
    {
        options.ServerInfo = new()
        {
            Name = "dddjnet-mcp-server",
            Version = "1.0.0",
        };
    })
    .WithStdioServerTransport()
    .WithTools<AggregateTool>()
    .WithTools<ValueObjectTool>()
    .WithTools<DomainEventTool>()
    .WithTools<IntegrationEventTool>()
    .WithTools<SpecificationTool>()
    .WithTools<UnitTestTool>()
    .WithTools<ExplainPatternTool>();

await builder.Build().RunAsync();
