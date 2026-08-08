<div align="center">

# 🛠️ DDDJNet 故障排查 & 常见问题

速查表：90% 的人卡过的问题都在这里

</div>

---

## 🏗️ 编译期

### ❌ `error CS0246: The type or namespace name 'X' could not be found`

**原因**：缺少 `using` 引用，或项目依赖缺失。
**排查**：

```bash
# 1. 检查项目引用
dotnet list src/DDDJNet.Api/DDDJNet.Api.csproj reference

# 2. 强制重新还原
dotnet restore --force

# 3. 清空 bin/obj
rm -rf src/*/bin src/*/obj tests/*/bin tests/*/obj
dotnet build
```

---

### ❌ `error NU1605: Detected package downgrade`

**原因**：传递依赖把某个包降到了低于你显式声明的版本。
**修复**：在出错的 `.csproj` 里把那个包显式升到所需版本：

```xml
<PackageReference Include="Microsoft.Extensions.Resilience" Version="10.0.0" />
```

---

### ❌ `error CS8805: Program using top-level statements must be an executable`

**原因**：`Aspire.AppHost.Sdk` 不自动给项目加 `<OutputType>Exe</OutputType>`。
**修复**：

```xml
<PropertyGroup>
  <OutputType>Exe</OutputType>     <!-- ← 加这一行 -->
  <TargetFramework>net10.0</TargetFramework>
  <IsAspireHost>true</IsAspireHost>
</PropertyGroup>
```

---

### ❌ `warning ASPIRE004: ... is referenced by an Aspire Host project, but it is not an executable`

**原因**：Aspire AppHost 把所有引用的项目都当 Aspire 资源，但 `ServiceDefaults` 是普通类库。
**修复**：

```xml
<ProjectReference Include="..\DDDJNet.ServiceDefaults\DDDJNet.ServiceDefaults.csproj"
                  IsAspireProjectResource="false" />
```

---

## 🚀 运行时

### ❌ `Unable to connect to the database`

**排查**：

```bash
# 1. PostgreSQL 容器在跑吗？
docker compose ps

# 2. 端口通吗？
docker compose exec postgres psql -U dddjnet -d dddjnet -c '\dt'

# 3. 应用配置里的连接串
cat src/DDDJNet.Api/appsettings.json | grep -i connection
```

**典型连接串**：

```json
{
  "ConnectionStrings": {
    "Default": "Host=localhost;Port=5432;Database=dddjnet;Username=dddjnet;Password=dddjnet"
  }
}
```

---

### ❌ 领域事件没有派发

**症状**：调用 `AggregateRoot.RaiseDomainEvent(...)` 后，对应的 `IDomainEventHandler<T>` 没执行。
**原因**：拦截器没装上，或聚合根没继承 `AggregateRoot<TId>`。
**检查**：

```csharp
// 1. 你的类必须继承 AggregateRoot<TId>，不是 Entity<TId>
public class Order : AggregateRoot<OrderId>  // ✅
public class Order : Entity<OrderId>         // ❌ 不会派发

// 2. 拦截器是否注册？
services.AddDbContext<ApplicationDbContext>((sp, opt) =>
{
    opt.UseNpgsql(...)
       .AddInterceptors(sp.GetRequiredService<DomainEventDispatchInterceptor>());
});

// 3. MediatR 也要注册
services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<...>());
```

---

### ❌ Outbox 表里有消息但没投递

**症状**：`outbox_messages` 表里有 `processed_on IS NULL` 的记录。
**排查**：

```bash
# 1. 后台 worker 在跑吗？
# 启动日志里应该看到: 🚀 OutboxProcessor 启动

# 2. 数据库连接串正确吗？
# 3. IIntegrationEventPublisher 是否抛异常？
```

**常见原因**：

| 现象 | 原因 | 修复 |
|------|------|------|
| 一直重试 | `EventType` 找不到类（程序集未加载） | `eventType` 必须是 `GetType().FullName` 且应用能加载到那个程序集 |
| 一直重试 | JSON 反序列化失败 | 用 `JsonSerializerOptions { PropertyNamingPolicy = CamelCase }` |
| 一直重试 | 外部 broker 不可达 | 检查连接串/网络；看 OutboxProcessorOptions 的 `MaxRetries` |
| 超过 MaxRetries 后还在 | 死信未实现 | v0.3 计划加入 `outbox_dead_letters` 表 |

---

### ❌ 测试报 `InvalidOperationException: Cannot consume a second operation...`

**原因**：单元测试里一个聚合根连续触发了多个 `RaiseDomainEvent`，但测试用 `Assert` 多次读取。
**修复**：测试时用 `aggregate.DomainEvents.ToList()` 先快照，再 `ShouldHaveCount`。

---

## 🐳 容器化

### ❌ `docker compose up` 提示端口占用

```bash
# 看谁占了 5432
lsof -i :5432

# 改 docker-compose.yml
ports:
  - "5433:5432"   # 把主机端口换成 5433
```

记得同步改应用里的连接串端口。

---

### ❌ Aspire Dashboard 打不开

**症状**：浏览器访问 `http://localhost:15000` 无响应。
**原因**：Aspire 13 默认会分配随机端口。
**修复**：

```csharp
// AppHost/Program.cs
var api = builder.AddProject<Projects.DDDJNet_Api>("api")
    .WithExternalHttpEndpoints();   // ← 确保有这行
```

或者直接看启动日志里的 URL。

---

## 🔍 调试技巧

### 看 EF Core 生成的 SQL

```json
// appsettings.Development.json
{
  "Logging": {
    "LogLevel": {
      "Microsoft.EntityFrameworkCore.Database.Command": "Information"
    }
  }
}
```

### 看 Outbox 队列

```sql
-- 当前待投递
SELECT id, event_type, occurred_on, retry_count, next_retry_on, error
FROM outbox_messages
WHERE processed_on IS NULL
ORDER BY occurred_on;

-- 最近 10 条已投递
SELECT id, event_type, occurred_on, processed_on
FROM outbox_messages
WHERE processed_on IS NOT NULL
ORDER BY processed_on DESC
LIMIT 10;

-- 平均处理延迟
SELECT AVG(EXTRACT(EPOCH FROM (processed_on - occurred_on))) AS avg_seconds
FROM outbox_messages
WHERE processed_on IS NOT NULL
AND processed_on > now() - interval '1 hour';
```

### 看健康检查

```bash
# 活着吗？
curl http://localhost:5000/health/live
# {"status":"Healthy"}

# 能接流量吗？
curl http://localhost:5000/health/ready
# {"status":"Healthy","checks":[{"name":"postgres","status":"Healthy",...}]}
```

### 看 Prometheus 指标

```bash
curl http://localhost:5000/metrics | head -50
```

关键指标：
- `dddjnet_outbox_processed_total`
- `dddjnet_outbox_failed_total`
- `http_server_request_duration_seconds`

---

## 🆘 还没解决？

1. 搜 [GitHub Issues](https://github.com/yourname/DDDJNet/issues)（可能别人遇到过了）
2. 搜 [GitHub Discussions](https://github.com/yourname/DDDJNet/discussions)（问答区）
3. 新建 Issue，附上：
   - 复现步骤
   - 期望 vs 实际
   - 环境信息（OS / .NET 版本 / Docker 版本）
   - 关键日志 / 截图

我们承诺：**24 小时内首响应**。
