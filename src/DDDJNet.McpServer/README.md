# DDDJNet.McpServer

> 让你的 AI 编辑器(Claude / Cursor / GitHub Copilot)成为"DDD 领域建模专家"。

## 🤖 这是什么?

`DDDJNet.McpServer` 是一个 **MCP (Model Context Protocol) Server**,
暴露一组"领域建模工具"给你的 AI 助手。装上后,你就可以在 Claude Desktop 或 Cursor 里:

> "帮我生成一个 Order 聚合根,带状态机、Result 模式、领域事件。"

AI 助手会直接调用 DDDJNet 的代码生成工具,产出符合 DDDJNet 规范的代码。

## 🛠 提供的工具(规划中)

| 工具名 | 作用 |
|--------|------|
| `generate_aggregate` | 输入聚合名 + 字段,生成 `AggregateRoot<TId>` 骨架 |
| `generate_value_object` | 生成 `ValueObject` 子类 |
| `generate_domain_event` | 生成 `DomainEvent` |
| `generate_integration_event` | 生成 `IntegrationEvent` |
| `generate_specification` | 生成 `Specification<T>` 规约类 |
| `generate_unit_test` | 输入领域方法,生成 xUnit 测试 |
| `explain_ddd_pattern` | 解释任意 DDD 模式的应用方式 |

## 🚀 启动

```bash
dotnet run --project src/DDDJNet.McpServer
```

## 🔌 配置到 Claude Desktop

```json
{
  "mcpServers": {
    "dddjnet": {
      "command": "dotnet",
      "args": ["run", "--project", "src/DDDJNet.McpServer"]
    }
  }
}
```

## 📍 路线

- [ ] v0.1: 与 [MCP C# SDK](https://github.com/modelcontextprotocol/csharp-sdk) 1.0 GA 同步 GA
- [ ] v0.2: 提供 5 个核心工具的"基础版"
- [ ] v0.3: 内嵌 RAG(领域模式 + 业务上下文)
- [ ] v1.0: 全工具 + Aspire Dashboard 集成

详细规划见 [docs/MCP.md](../docs/MCP.md)。
