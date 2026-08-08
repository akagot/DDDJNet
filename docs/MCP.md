# 🤖 DDDJNet MCP Server 规划

> 让你的 AI 编程助手成为"DDD 领域建模专家"。

## 什么是 MCP?

**Model Context Protocol (MCP)** 是 Anthropic 在 2024 年底推出的开放协议,
用于让 AI 助手(Claude / Cursor / GitHub Copilot / Continue.dev 等)与外部工具/数据源标准化对接。
到 2025 年,MCP 已被 Anthropic / OpenAI / Google 三大厂商共同支持,成为 AI 工具集成的"事实标准"。

简单说:装上 MCP Server 后,你的 AI 助手就能"看到"DDDJNet 的代码生成能力,
直接在对话里说"帮我生成一个 Order 聚合根",它就会调用 DDDJNet 的工具产出符合规范的代码。

## DDDJNet.McpServer 提供的工具(规划)

| 工具名 | 用途 | 状态 |
|--------|------|------|
| `generate_aggregate` | 输入聚合名+字段列表,生成 `AggregateRoot<TId>` 骨架 | ⏳ v0.2 |
| `generate_value_object` | 生成 `ValueObject` 子类 | ⏳ v0.2 |
| `generate_domain_event` | 生成 `DomainEvent` 记录 | ⏳ v0.2 |
| `generate_integration_event` | 生成 `IntegrationEvent` 记录 | ⏳ v0.2 |
| `generate_specification` | 生成 `Specification<T>` | ⏳ v0.3 |
| `generate_unit_test` | 输入领域方法,生成 xUnit 测试 | ⏳ v0.3 |
| `explain_ddd_pattern` | 解释任意 DDD 模式 | ⏳ v0.4 |
| `validate_aggregate_design` | 审查聚合根设计是否符合 DDD 原则 | ⏳ v0.4 |
| `ddd_scaffold_bounded_context` | 一键脚手架:聚合 + 仓储 + 端点 + 测试 | ⏳ v1.0 |

## 启动方式

```bash
# 1. 启动 MCP Server(stdio 模式)
dotnet run --project src/DDDJNet.McpServer

# 2. 配置到 Claude Desktop(~/.config/claude_desktop_config.json)
{
  "mcpServers": {
    "dddjnet": {
      "command": "dotnet",
      "args": ["run", "--project", "/path/to/DDDJNet/src/DDDJNet.McpServer"]
    }
  }
}

# 3. 在 Claude 里直接对话
# "用 DDDJNet 帮我生成一个 Order 聚合,带状态机和 Result 模式"
```

## 技术栈

- **MCP C# SDK**: [modelcontextprotocol/csharp-sdk](https://github.com/modelcontextprotocol/csharp-sdk)(1.0 GA 后接入)
- **传输**: stdio(本地) / SSE(远程)
- **嵌入知识**: DDD 模式 + DDDJNet 自身代码 + Ardalis / Eric Evans / Vaughn Vernon 三本经典
- **LLM 增强**: 内置 Prompt Templates,可选 RAG(用 EF Core 10 Vector 搜索)

## 为什么这是"杀手锏"功能?

到 2025 年,**AI Native 开发**正在重塑所有框架:

| 框架 | AI 支持 |
|------|---------|
| ABP | 仅 IDE 模板,无 AI 集成 |
| Furion | 无 |
| CleanArch 模板 | 无 |
| MassTransit | 仅文档 |
| **DDDJNet** | **内置 MCP Server,直接驱动 AI 生成合规代码** |

> 想象一下:你打开 Cursor,写一句"用 DDDJNet 生成 Payment 限界上下文,3 个聚合、2 个值对象、5 个领域事件",它直接给你一套能跑、能测的代码 —— 这就是 DDDJNet 的差异化。

## 路线图

| 版本 | 时间 | 状态 | 内容 |
|------|------|------|------|
| v0.1 | 2025 Q4 | ✅ 占位 | 项目脚手架 + README |
| v0.2 | 2026 Q1 | ⏳ | 5 个核心工具(基础版) |
| v0.3 | 2026 Q2 | ⏳ | 工具链完善 + CI/CD |
| v0.4 | 2026 Q3 | ⏳ | 解释工具 + 审查工具 |
| v1.0 | 2026 Q4 | ⏳ | 全工具 + RAG + Aspire 集成 |

## 参考资料

- [Anthropic: Introducing the Model Context Protocol](https://www.anthropic.com/news/model-context-protocol)
- [MCP 官方文档](https://modelcontextprotocol.io)
- [MCP C# SDK](https://github.com/modelcontextprotocol/csharp-sdk)
- [.NET Blog: Building AI Apps with .NET 9](https://devblogs.microsoft.com/dotnet/building-ai-applications-with-dotnet/)
