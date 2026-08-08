# 📡 DDDJNet 可观测性(Observability)

> "在生产环境遇到问题时,你最想要的不是更多功能,而是**更清晰的视角**。"

## 三大支柱

```
              Trace 链路追踪
              ↓
              ↓    ↑    ↓
            Logs 日志    Metrics 指标
```

| 支柱 | 回答的问题 | 工具 |
|------|-----------|------|
| **Trace** | "一个请求经过了哪些服务、耗时多少?" | OpenTelemetry → Jaeger / Tempo / Zipkin |
| **Metrics** | "现在 QPS 多高?P99 多少?错误率多少?" | OpenTelemetry → Prometheus → Grafana |
| **Logs** | "刚才那条报错发生了什么?" | Serilog + 结构化日志 + Loki / ELK |

## 框架开箱即用

`DDDJNet.ServiceDefaults` 已默认接入:

- **OpenTelemetry** 自动追踪:
  - ASP.NET Core(HTTP 请求 + 路由)
  - HttpClient(出站调用)
  - EF Core(SQL 语句)
  - MediatR(命令/查询)
  - `DDDJNet.*` 自定义 ActivitySource
- **OpenTelemetry Metrics** 自动采集:
  - ASP.NET Core 指标
  - HttpClient 指标
  - .NET 运行时指标(GC、线程池、内存)
  - `DDDJNet.*` 自定义 Meter
- **OpenTelemetry Logs** + **Serilog** 桥接:
  - 结构化日志(关联 TraceId)
  - 控制台 / OTLP 双输出

## 接入监控后端

### 本地开发(无配置 = 零负担)

```bash
dotnet run
# 控制台自动输出 Trace + 日志
# /metrics 端点暴露 Prometheus 格式
# /health/live + /health/ready 暴露健康检查
```

### 接入 Aspire Dashboard(推荐)

```bash
cd src/DDDJNet.AppHost
dotnet run
# 浏览器自动打开 http://localhost:15000
# 在 Dashboard 里看:结构化日志、Trace 拓扑图、Metrics 曲线
```

### 接入 Grafana + Tempo + Loki(生产)

```bash
# 1. 启动 OpenTelemetry Collector
docker run -d --name otel-collector -p 4317:4317 otel/opentelemetry-collector

# 2. 配置应用
export OTEL_EXPORTER_OTLP_ENDPOINT=http://localhost:4317
dotnet run

# 3. Grafana 配置 Tempo / Loki / Prometheus 数据源,导入 DDDJNet Dashboard
```

## 自定义业务指标

```csharp
public static class BusinessMetrics
{
    public static readonly Meter Meter = new("DDDJNet.Business");

    public static readonly Counter<long> OrdersPlaced =
        Meter.CreateCounter<long>("orders.placed", description: "已下单订单数");

    public static readonly Histogram<double> OrderProcessingTime =
        Meter.CreateHistogram<double>("orders.processing.time", unit: "ms");

    public static readonly UpDownCounter<int> ActiveCarts =
        Meter.CreateUpDownCounter<int>("carts.active");
}

// 在业务代码里:
BusinessMetrics.OrdersPlaced.Add(1);
var sw = Stopwatch.StartNew();
// ... 处理订单 ...
BusinessMetrics.OrderProcessingTime.Record(sw.Elapsed.TotalMilliseconds);
```

## 自定义 Trace

```csharp
private static readonly ActivitySource Source = new("DDDJNet.Ordering");

public async Task<OrderId> PlaceAsync(...)
{
    using var activity = Source.StartActivity("order.place");
    activity?.SetTag("customer.id", customerId.Value.ToString());
    activity?.SetTag("line.count", lines.Count);

    try
    {
        // 业务逻辑
        var result = DoPlace(...);
        activity?.SetStatus(ActivityStatusCode.Ok);
        return result;
    }
    catch (Exception ex)
    {
        activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
        throw;
    }
}
```

## 健康检查

| 端点 | 用途 | 检查项 |
|------|------|--------|
| `/health/live` | 存活探针 | 仅检查进程是否响应(防级联重启) |
| `/health/ready` | 就绪探针 | DB / Redis / MQ 等依赖(决定是否接流量) |

K8s 配置示例:
```yaml
livenessProbe:
  httpGet: { path: /health/live, port: 8080 }
  initialDelaySeconds: 10
  periodSeconds: 30
readinessProbe:
  httpGet: { path: /health/ready, port: 8080 }
  initialDelaySeconds: 5
  periodSeconds: 10
```

## 关联日志(Logs with TraceId)

所有日志自动带 `traceId` + `spanId`,Grafana/Loki/Kibana 都可以一键跳到对应 Trace:

```json
{
  "@t": "2026-08-08T07:12:34.567Z",
  "@l": "Information",
  "@mt": "Order {OrderId} placed by {CustomerId}",
  "OrderId": "0190a3b4-...",
  "CustomerId": "0190a3b5-...",
  "traceId": "abc123...",
  "spanId": "def456..."
}
```

## 推荐的可观测性栈

### 个人/小团队(< 100 万请求/月)
- Aspire Dashboard(免费、本地)
- OpenTelemetry + Console Exporter(开发)
- OpenTelemetry + Prometheus Exporter(生产)

### 中型团队(100 万 - 1 亿请求/月)
- Grafana Cloud(托管,免费 10GB/月)
- 包含 Loki / Tempo / Prometheus 全家桶

### 大型团队(> 1 亿请求/月)
- 自建:Prometheus + Mimir + Loki + Tempo + Grafana
- 商业:Datadog / New Relic / Dynatrace
- 企业版:OpenObserve / HyperDX

## 写一个 Grafana Dashboard(示例)

DDDJNet 推荐 4 个核心面板:

1. **Red metrics** (请求率 / 错误率 / 耗时):
   - `rate(http_requests_total[5m])`
   - `rate(http_requests_total{status=~"5.."}[5m]) / rate(http_requests_total[5m])`
   - `histogram_quantile(0.99, rate(http_request_duration_seconds_bucket[5m]))`

2. **业务指标**:
   - `orders.placed` 速率
   - `orders.processing.time` P50/P95/P99

3. **基础设施**:
   - GC 暂停时间(`dotnet.gc.pause_time`)
   - 线程池队列长度(`dotnet.thread_pool.queue_length`)

4. **依赖**:
   - DB 连接池等待数
   - Outbox 处理延迟
   - MQ 投递成功率

## 写在最后

> 可观测性不是"装上 OpenTelemetry 就完事",而是一种**"为失败而设计"**的工程文化:
> 任何一行关键代码,都要能回答"它现在在干嘛、为什么这样、有没有出问题"。

DDDJNet 把这种文化**沉淀成默认配置** —— 你写的第一行业务代码,就已经在生产级的可观测体系下运行。
