<div align="center">

# 🏃 DDDJNet 快速上手

**从零到跑通的保姆级教程 · 5 分钟极速版 + 30 分钟完整版 + 首次 PR 指南**

> 适用于 **Windows / macOS / Linux** 三种开发环境，包含 Docker 与无 Docker 两条路。

</div>

---

## 📑 目录

- [🕐 5 分钟极速版](#-5-分钟极速版)
- [🎓 30 分钟完整版](#-30-分钟完整版)
  - [Step 1：工具链准备](#step-1工具链准备)
  - [Step 2：克隆 & 还原](#step-2克隆--还原)
  - [Step 3：启动 PostgreSQL](#step-3启动-postgresql)
  - [Step 4：启动 API](#step-4启动-api)
  - [Step 5：Scalar 文档](#step-5scalar-文档)
- [🛒 端到端实战：下一个订单](#-端到端实战下一个订单)
- [🎟️ 添加优惠券：第二个 Bounded Context](#%EF%B8%8F-添加优惠券第二个-bounded-context)
- [🖥️ 可视化查看：Scalar + Aspire Dashboard](#%EF%B8%8F-可视化查看scalar--aspire-dashboard)
- [🧪 测试体验：50+ 单元测试](#-测试体验50-单元测试)
- [🛠️ 常见错误排查（必读）](#%EF%B8%8F-常见错误排查必读)
- [🚀 Aspire 编排启动](#-aspire-编排启动)
- [🌿 第一次提交 PR 指南](#-第一次提交-pr-指南)
- [⏭️ 下一步该干嘛](#%EF%B8%8F-下一步该干嘛)
- [🏗️ 架构图](#%EF%B8%8F-架构图)

---

## 🕐 5 分钟极速版

> **只想跑起来？** 复制下面 3 条命令，一杯咖啡的功夫就搞定 ☕

```bash
# 1. 启动 PostgreSQL（默认账号 postgres/postgres，数据库 dddjnet）
docker compose up -d

# 2. 启动 API（首次会自动迁移建表）
cd src/DDDJNet.Api && dotnet run

# 3. 打开浏览器，看一眼交互式 API 文档
# Windows (PowerShell)
start http://localhost:5000/scalar
# macOS
open http://localhost:5000/scalar
# Linux
xdg-open http://localhost:5000/scalar
```

看到 `Now listening on: http://localhost:5000` 就 OK 了。然后跳到 [🛒 端到端实战](#-端到端实战下一个订单) 用 curl 下一个订单试试。

> 💡 没有 Docker？跳到 [Step 3：启动 PostgreSQL](#step-3启动-postgresql) 的"无 Docker 备选方案"一节。

---

## 🎓 30 分钟完整版

> 这一节假设你是 **第一次接触 DDDJNet**。如果你已经跑通过、只是想回顾某个步骤，可以用左侧目录跳转。

### Step 1：工具链准备

#### 1.1 .NET 10 SDK（必需）

DDDJNet 锁定了 **.NET 10** 作为唯一运行时。请按你的操作系统选择安装方式：

| 操作系统 | 推荐安装方式 | 验证命令 |
|---------|------------|---------|
| **Windows** | 下载 [dotnet-10.0 SDK 安装器](https://dotnet.microsoft.com/download/dotnet/10.0)（`.exe`）<br>或 `winget install Microsoft.DotNet.SDK.10` | `dotnet --version` |
| **macOS** | `brew install dotnet@10`<br>或下载 `.pkg` 安装器 | `dotnet --version` |
| **Linux (Ubuntu/Debian)** | 参考 [微软官方脚本](https://learn.microsoft.com/dotnet/core/install/linux-scripted-manual#scripted-install)：<br>`wget https://dot.net/v1/dotnet-install.sh`<br>`chmod +x dotnet-install.sh`<br>`./dotnet-install.sh --channel 10.0 --install-dir $HOME/.dotnet` | `~/.dotnet/dotnet --version` |

**期望输出**（任一即可）：

```bash
$ dotnet --version
10.0.100      # 预览版也行
10.0.101      # Patch 版本也行
```

> ⚠️ **不要安装** .NET 9 或更早的 SDK——项目用到了 .NET 10 才有的 `HybridCache`、`Lock`、`Guid.CreateVersion7()` 等 API。

#### 1.2 IDE（三选一）

| IDE | 适用平台 | 安装 |
|-----|---------|------|
| 🥇 **JetBrains Rider 2025.3+** | Win/Mac/Linux | [jetbrains.com/rider](https://www.jetbrains.com/rider/) — 开源项目可申请免费 License |
| 🥈 **Visual Studio Code** + C# Dev Kit 扩展 | Win/Mac/Linux | [code.visualstudio.com](https://code.visualstudio.com/) + 扩展市场搜 "C# Dev Kit" |
| 🥉 **Visual Studio 2026** | Windows | [visualstudio.microsoft.com](https://visualstudio.microsoft.com/) — 选 "ASP.NET 和 Web 开发" 工作负载 |

**VS Code 推荐扩展**：

- C# Dev Kit（必装）
- .NET Runtime Install Tool
- GitLens
- Markdown All in One（看文档）
- NuGet Gallery
- Test Adapter（看 xUnit 结果）

#### 1.3 Docker（推荐装，但不是必须）

| OS | 安装 |
|----|------|
| Windows | [Docker Desktop for Windows](https://www.docker.com/products/docker-desktop/)（需启用 WSL2） |
| macOS | [Docker Desktop for Mac](https://www.docker.com/products/docker-desktop/)（Apple Silicon 原生） |
| Linux | `curl -fsSL https://get.docker.com \| sh` + `sudo usermod -aG docker $USER`（需重启 shell） |

验证：

```bash
docker --version          # 期望: Docker version 24.x 或更高
docker compose version    # 期望: Docker Compose version v2.x
```

> 💡 **不想装 Docker？** 跳到 [Step 3 末尾的"无 Docker 备选方案"](#-无-docker-备选方案) 装本地 PostgreSQL 或用 SQLite。

#### 1.4 Git（必装）

```bash
git --version    # 期望: git version 2.30+
```

#### 1.5 完整环境自检

复制下面整段到终端，全部有 ✅ 才算就绪：

**Windows (PowerShell)：**

```powershell
dotnet --version           # 应显示 10.0.x ✅
docker --version           # 应显示 24.x 或更高 ✅
git --version              # 应显示 2.30+ ✅
```

**macOS / Linux (bash/zsh)：**

```bash
dotnet --version           # 应显示 10.0.x ✅
docker --version           # 应显示 24.x 或更高 ✅
git --version              # 应显示 2.30+ ✅
```

---

### Step 2：克隆 & 还原

#### 2.1 克隆仓库

```bash
# 方式 A:用 SSH（推荐，无需每次输密码）
git clone git@github.com:DDDJNet/DDDJNet.git
cd DDDJNet

# 方式 B:用 HTTPS
git clone https://github.com/DDDDJNet/DDDJNet.git
cd DDDJNet
```

#### 2.2 还原 NuGet 包

```bash
dotnet restore
```

`dotnet restore` 会拉一堆 NuGet 包（MediatR、EF Core、Mapster、Npgsql、Serilog……），第一次喝口水等一下。

#### 2.3 验证还原成功

```bash
dotnet build
```

期望看到：

```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

> ⚠️ 如果出现 `NU1605: Detected package downgrade` 之类的警告——通常是 .NET SDK 版本不对。请回到 [Step 1.1](#11-net-10-sdk必需) 确认安装的是 .NET 10。

---

### Step 3：启动 PostgreSQL

#### ✅ 方式 A：用 Docker（推荐）

仓库根目录的 `docker-compose.yml` 已经把一切都写好了，直接：

```bash
docker compose up -d
```

✅ **验证成功：**

```bash
docker compose ps
# NAME                STATUS          PORTS
# dddjnet-postgres    Up (healthy)    0.0.0.0:5432->5432/tcp
```

看到 `Up (healthy)` 就说明 PostgreSQL 在跑了。

> 🔧 想改账号密码？编辑 `docker-compose.yml` 和 `src/DDDJNet.Api/appsettings.json` 里的 `ConnectionStrings:DefaultConnection`，两边保持一致即可。

---

#### 🛟 无 Docker 备选方案

如果你不想装 Docker，可以选下面任意一种：

##### 备选 1：本机装 PostgreSQL 17

| OS | 安装 |
|----|------|
| **Windows** | [EnterpriseDB 安装器](https://www.enterprisedb.com/downloads/postgres-postgresql-downloads) |
| **macOS** | `brew install postgresql@17`<br>启动：`brew services start postgresql@17` |
| **Linux (Ubuntu/Debian)** | `sudo apt install postgresql-17` |

**初始化数据库**（首次安装后）：

```bash
# macOS
psql -U postgres
CREATE DATABASE dddjnet;
ALTER USER postgres WITH PASSWORD 'postgres';
\q

# Linux（Debian 系）
sudo -u postgres psql
CREATE DATABASE dddjnet;
ALTER USER postgres WITH PASSWORD 'postgres';
\q
```

**确认监听端口**：

```bash
# macOS / Linux
ss -ltn | grep 5432    # 应看到 0.0.0.0:5432 或 *:5432

# Windows
netstat -an | findstr 5432
```

如果 PostgreSQL 监听的是 Unix Socket（默认），需要改 `postgresql.conf`：

```bash
# Linux 编辑 /etc/postgresql/17/main/postgresql.conf
listen_addresses = 'localhost'      # 确保这行存在
# 编辑 /etc/postgresql/17/main/pg_hba.conf
host    all             all             127.0.0.1/32            md5
# 然后重启: sudo systemctl restart postgresql
```

---

##### 备选 2：换 SQLite（最轻量）

如果你只想跑通业务、不在乎数据库特性：

1. 改 `src/DDDJNet.Api/DDDJNet.Api.csproj`，把 `Npgsql.EntityFrameworkCore.PostgreSQL` 注释掉，加 `Microsoft.EntityFrameworkCore.Sqlite`。
2. 改 `src/DDDJNet.Infrastructure/DependencyInjection.cs`，把 `UseNpgsql(...)` 改成 `UseSqlite("Data Source=dddjnet.db")`。
3. 删除 `src/DDDJNet.Infrastructure/Persistence/Migrations`（如果有）。
4. 重新 `dotnet build` → `dotnet run`。

> ⚠️ **注意**：SQLite 不支持 `jsonb` / 部分 Postgres 扩展，但 DDDJNet 的核心业务流程都能跑。

---

##### 备选 3：使用云端 PostgreSQL

不想本地装任何东西？用 [Neon](https://neon.tech) 免费档（512 MB 永久免费）：

1. 注册并创建一个项目，拿到连接串，类似：
   ```
   postgresql://neondb_owner:xxx@ep-xxx.us-east-2.aws.neon.tech/neondb?sslmode=require
   ```
2. 把它填到 `src/DDDJNet.Api/appsettings.Development.json` 的 `ConnectionStrings.DefaultConnection`。

> 🐢 缺点：跨太平洋延迟较高（200ms+），不适合压力测试，但跑流程完全够用。

---

### Step 4：启动 API

```bash
cd src/DDDJNet.Api
dotnet run
```

**首次启动会做三件事：**

1. **自动迁移建表** — 因为 `appsettings.json` 里 `Database.AutoMigrate = true`
2. **注入 DDDJNet 服务默认值** — OpenTelemetry、健康检查、弹性 HTTP
3. **注册业务端点** — 订单、商品、客户、库存、优惠券

看到下面这行就说明服务起来了：

```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
🎉 恭喜！你的 DDDJNet 跑起来了。
```

#### 自定义端口

如果 5000 端口被占用：

```bash
# 临时换端口
ASPNETCORE_URLS=http://localhost:5050 dotnet run

# 永久改端口
# 编辑 src/DDDJNet.Api/Properties/launchSettings.json
# 把 "applicationUrl" 改成 ["http://localhost:5050"]
```

---

### Step 5：Scalar 文档

浏览器打开 👉 **http://localhost:5000/scalar**

你会看到多个 Tag 分组：**Customers / Products / Inventory / Orders / Coupons**。每个端点都能在网页里直接点 "Send" 试。

> 🎨 Scalar 是 .NET 9+ 内置的下一代 API 文档（比传统 Swagger UI 颜值高、交互好），DDDJNet 默认就接好。
>
> ⚠️ **只开发环境可见**：Scalar 只在 `ASPNETCORE_ENVIRONMENT=Development` 时挂载。生产环境会返回 404。

---

## 🛒 端到端实战：下一个订单

我们用 `curl` 走完真实业务链路，体验 **聚合根 + 领域事件 + Result 模式 + 状态机** 是怎么协同工作的。

> 🧠 **小贴士：** 每一步的 `<your-id>` 都是真实生成的 GUID，需要你把上一步的返回值抄下来用。养成"看响应、记 ID、传下一步"的肌肉记忆。

### Step 1 · 创建客户（Customer）

```bash
curl -X POST http://localhost:5000/api/v1/customers \
  -H "Content-Type: application/json" \
  -d '{
    "name": "小明",
    "email": "xiaoming@example.com",
    "province": "北京",
    "city": "北京市",
    "street": "朝阳区望京 SOHO T1"
  }'
```

**✅ 成功输出示例：**

```json
{
  "id": "8f1c7a2e-3d4b-4f9c-9a1e-7e2b4d3a21f0",
  "name": "小明",
  "email": "xiaoming@example.com",
  "address": {
    "province": "北京",
    "city": "北京市",
    "street": "朝阳区望京 SOHO T1"
  }
}
```

📌 **把 `"id"` 记下来，赋值给变量：**

**Windows (PowerShell)：**
```powershell
$CUSTOMER_ID = "8f1c7a2e-3d4b-4f9c-9a1e-7e2b4d3a21f0"
```

**macOS / Linux (bash/zsh)：**
```bash
CUSTOMER_ID="8f1c7a2e-3d4b-4f9c-9a1e-7e2b4d3a21f0"
```

> 💡 **背后发生的事：** `CreateCustomerCommand` 走 MediatR pipeline（Logging → Validation → Handler），Handler 调用 `Customer.Create()` 工厂方法，聚合根校验 Email 值对象、Address 值对象后落库。

### Step 2 · 创建商品（Product）

```bash
curl -X POST http://localhost:5000/api/v1/products \
  -H "Content-Type: application/json" \
  -d '{
    "name": "机械键盘",
    "sku": "KB-001",
    "price": 399.00,
    "currency": "CNY",
    "initialStock": 50
  }'
```

**✅ 成功输出示例：**

```json
{
  "id": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "name": "机械键盘",
  "sku": "KB-001",
  "price": 399.00,
  "currency": "CNY"
}
```

```bash
PRODUCT_ID="a1b2c3d4-e5f6-7890-abcd-ef1234567890"
```

### Step 3 · 初始化库存（Inventory）

库存是独立的 Bounded Context——商品目录只管"是什么"，库存只管"有多少、在哪"。

```bash
curl -X POST http://localhost:5000/api/v1/inventory/items \
  -H "Content-Type: application/json" \
  -d '{
    "productId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
    "sku": "KB-001",
    "initialOnHand": 100,
    "warehouse": "WH-BJ-01",
    "lowStockThreshold": 10
  }'
```

### Step 4 · 下单（体验领域事件自动派发 🎉）

```bash
curl -X POST http://localhost:5000/api/v1/orders \
  -H "Content-Type: application/json" \
  -d '{
    "customerId": "8f1c7a2e-3d4b-4f9c-9a1e-7e2b4d3a21f0",
    "currency": "CNY",
    "lines": [
      { "productId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890", "quantity": 2 }
    ]
  }'
```

**✅ 成功输出示例：**

```json
{
  "id": "c3d4e5f6-a7b8-9012-cdef-345678901234",
  "customerId": "8f1c7a2e-...",
  "status": "Pending",
  "total": 798.00,
  "currency": "CNY",
  "lines": [
    { "productId": "a1b2c3d4-...", "sku": "KB-001", "quantity": 2, "unitPrice": 399.00 }
  ],
  "createdOn": "2026-08-08T10:23:45Z"
}
```

```bash
ORDER_ID="c3d4e5f6-a7b8-9012-cdef-345678901234"
```

🔔 **看 API 控制台！** 你会看到：

```
🎉 订单已下单!订单号: c3d4e5f6-..., 客户: 小明, 金额: 798 CNY
```

这一行就是 **领域事件在工作**——`Order.RaiseDomainEvent(new OrderPlacedEvent(...))` 在 `SaveChanges` 时被 `DomainEventDispatchInterceptor` 通过 MediatR 发布，`OrderPlacedEventHandler` 接到后打印日志。**业务逻辑和副作用完全解耦。**

#### 🧩 下单时序图

```mermaid
sequenceDiagram
    autonumber
    actor C as Client (curl)
    participant E as OrderEndpoints
    participant H as CreateOrderHandler
    participant O as Order (Aggregate)
    participant D as DomainEventDispatchInterceptor
    participant M as MediatR
    participant H2 as OrderPlacedEventHandler
    participant DB as PostgreSQL

    C->>E: POST /api/v1/orders
    E->>H: CreateOrderCommand (via MediatR)
    Note over H: ValidationBehavior<br/>LoggingBehavior
    H->>O: Order.Place(customerId, lines)
    O->>O: 校验不变量:<br/>至少 1 个 line、库存、客户存在
    O-->>H: 聚合根 + DomainEvents
    H->>DB: SaveChanges (via Repository)
    DB-->>H: OK
    H->>D: SaveChanges 拦截器接管
    D->>M: Publish(OrderPlacedEvent)
    M->>H2: Handle(OrderPlacedEvent)
    H2-->>C: 控制台打印 "🎉 订单已下单!"
    D-->>E: 清空 DomainEvents
    E-->>C: 201 Created + OrderDto
```

### Step 5 · 查订单

```bash
# 单个
curl http://localhost:5000/api/v1/orders/c3d4e5f6-a7b8-9012-cdef-345678901234

# 分页列表
curl "http://localhost:5000/api/v1/orders?page=1&pageSize=20"
```

**✅ 成功输出示例（列表）：**

```json
{
  "items": [
    {
      "id": "c3d4e5f6-a7b8-9012-cdef-345678901234",
      "customerId": "8f1c7a2e-...",
      "status": "Pending",
      "total": 798.00,
      "currency": "CNY"
    }
  ],
  "page": 1,
  "pageSize": 20,
  "totalCount": 1
}
```

### Step 6 · 改订单状态（状态机 + Result 模式 + 409）

DDDJNet 的状态机是显式枚举转换，非法转换会被 `Order.UpdateStatus()` 守卫，Handler 返回 `Result.Failure(...)`，`MapError()` 自动映射成 **HTTP 409 Conflict**。

合法动作集合（以 `appsettings.json` 当前实现为准）：

| Action | 含义 | 前置状态 |
|--------|------|---------|
| `Pay` | 标记已支付 | `Pending` |
| `Cancel` | 取消订单 | `Pending`、`Paid` |
| `Ship` | 发货 | `Paid` |
| `Complete` | 完成 | `Shipped` |

```bash
# 1) 标记已支付
curl -X POST http://localhost:5000/api/v1/orders/c3d4e5f6-a7b8-9012-cdef-345678901234/actions \
  -H "Content-Type: application/json" \
  -d '{ "action": "Pay" }'
```

返回 **204 No Content**。

```bash
# 2) 再发一次同样的请求 —— 应当得到 409
curl -i -X POST http://localhost:5000/api/v1/orders/c3d4e5f6-a7b8-9012-cdef-345678901234/actions \
  -H "Content-Type: application/json" \
  -d '{ "action": "Pay" }'
```

**✅ 失败输出示例：**

```http
HTTP/1.1 409 Conflict
Content-Type: application/json

{
  "code": "order.invalid_transition",
  "description": "订单状态不能从 Paid 转换为 Paid",
  "status": 409
}
```

✨ **这就是 DDD 不变量守护 + Result 模式 + 自动 HTTP 映射 三件套的威力。** 业务规则在聚合根里，不在 Controller 里；HTTP 状态码由框架自动推断，不用手写 if/else。

---

## 🎟️ 添加优惠券：第二个 Bounded Context

优惠券是 DDDJNet 已经内置的第二个 Bounded Context，演示 **"在同一进程里，多个 BC 如何各管各的"**。

### 三步走：草稿 → 激活 → 领取

```bash
# 1) 运营草稿一张满减券
curl -X POST http://localhost:5000/api/v1/coupons \
  -H "Content-Type: application/json" \
  -d '{
    "name": "新人立减券",
    "code": "WELCOME20",
    "discountType": "Percentage",
    "discountValue": 20,
    "minOrderAmount": 100,
    "maxDiscountAmount": 50,
    "totalQuantity": 1000,
    "perUserLimit": 1,
    "validFrom": "2026-08-01T00:00:00Z",
    "validUntil": "2026-12-31T23:59:59Z"
  }'
```

**✅ 成功输出（注意 `status` 是 `Draft`）：**

```json
{
  "id": "d4e5f6a7-b8c9-0123-defa-456789012345",
  "code": "WELCOME20",
  "status": "Draft",
  "discount": { "type": "Percentage", "value": 20, "maxDiscountAmount": 50 }
}
```

```bash
COUPON_ID="d4e5f6a7-b8c9-0123-defa-456789012345"

# 2) 激活
curl -X POST http://localhost:5000/api/v1/coupons/$COUPON_ID/activate

# 3) 客户领取
curl -X POST http://localhost:5000/api/v1/coupons/claim \
  -H "Content-Type: application/json" \
  -d '{
    "code": "WELCOME20",
    "customerId": "8f1c7a2e-3d4b-4f9c-9a1e-7e2b4d3a21f0",
    "quantity": 1
  }'
```

`Coupon` 聚合根有自己的状态机（`Draft → Active → Exhausted / Expired`），`CouponClaim` 又是另一个聚合根记录"谁领了什么"——**两个聚合根同一上下文，但生命周期完全独立**，这就是 DDD 的威力。

---

## 🖥️ 可视化查看：Scalar + Aspire Dashboard

### Scalar（API 文档）

👉 <http://localhost:5000/scalar>

- 按 Tag 分组浏览（Customers / Products / Inventory / Orders / Coupons）
- 在线试请求，自带 curl / .NET / Python 代码片段
- 支持深色模式，颜值吊打传统 Swagger UI

### Aspire Dashboard（服务编排观测台）

仓库已经带好 `DDDJNet.AppHost`（.NET Aspire 13 模板），一行命令起 Dashboard：

```bash
cd src/DDDJNet.AppHost
dotnet run
```

浏览器打开 👉 <http://localhost:15000>

你会看到：

- **Resources** —— 当前注册的所有服务（API、Postgres、Redis 等，可加）
- **Structured Logs** —— Serilog + OpenTelemetry 关联 TraceId
- **Metrics** —— HTTP 请求 RPS、P95 延迟、EF Core 查询耗时
- **Traces** —— 分布式调用链（端到端追踪一个 /orders 请求从 Controller → Handler → Repository → Domain Event）

> 💡 Aspire Dashboard 是开发期的"上帝视角"——上生产请用 Grafana / Tempo / Jaeger 等专业工具。

---

## 🧪 测试体验：50+ 单元测试

DDDJNet 的测试覆盖了 **聚合根不变量、值对象相等性、规约求值器、库存扣减** 等核心 DDD 模式。

```bash
# 在仓库根目录
dotnet test

# 输出示例:
# Passed!  -- Failed: 0, Passed: 52, Skipped: 0, Total: 52
```

📚 **测试就是"如何使用框架"的活教材，强烈建议打开读一读：**

- `tests/DDDJNet.Tests/OrderAggregateTests.cs` —— 订单状态机、领域事件断言
- `tests/DDDJNet.Tests/InventoryAggregateTests.cs` —— 库存预占/释放的并发安全
- `tests/DDDJNet.Tests/CouponAggregateTests.cs` —— 折扣计算、有效期校验
- `tests/DDDJNet.Tests/ValueObjectAndProductTests.cs` —— 值对象相等性、Sku 格式
- `tests/DDDJNet.Tests/SpecificationTests.cs` —— 规约模式（组合查询条件）

### 跑单个测试

```bash
# 跑某个聚合的测试
dotnet test --filter "FullyQualifiedName~OrderAggregate"

# 跑某个测试方法
dotnet test --filter "FullyQualifiedName~OrderAggregateTests.MarkPaid_重复支付应返回409"

# 跑某个项目
dotnet test tests/DDDJNet.Tests/DDDJNet.Tests.csproj
```

### 看覆盖率（可选，需装 coverlet）

```bash
# 安装 coverlet（一次性）
dotnet tool install -g coverlet.console

# 生成覆盖率报告
dotnet test --collect:"XPlat Code Coverage"

# 报告在 tests/**/TestResults/*/coverage.cobertura.xml
# 用 ReportGenerator 把它转成 HTML 看
dotnet tool install -g dotnet-reportgenerator-globaltool
reportgenerator -reports:**/coverage.cobertura.xml -targetdir:CoverageReport -reporttypes:Html
open CoverageReport/index.html
```

---

## 🛠️ 常见错误排查（必读）

> 这一节按"出现频率"排序。**90% 的新手问题都能在这里找到答案。**

### 🔥 Q1：数据库连不上 / `Connection refused`

**症状：** 启动时 EF Core 抛 `NpgsqlException: Failed to connect to ::1/5432`

**排查步骤：**

```bash
# 1) 容器在跑吗？
docker compose ps
# 没有? docker compose up -d

# 2) 端口对吗?
docker compose port postgres 5432
# 应输出 0.0.0.0:5432

# 3) 直接 psql 测试一下
docker exec -it dddjnet-postgres psql -U postgres -d dddjnet
# \dt  列出所有表
# \q   退出

# 4) 看连接串对不对
cat src/DDDJNet.Api/appsettings.json
# 应当是:Host=localhost;Port=5432;Database=dddjnet;Username=postgres;Password=postgres
```

**最常见的坑：** `docker-compose.yml` 改了密码，但 `appsettings.json` 没同步 → 改一边的同时改另一边。

---

### 🔥 Q2：端口 5000 已被占用

**症状：** `Now listening on: http://localhost:5000` 之后立即崩溃，或 `address already in use`。

**Windows 排查：**
```powershell
# 找谁占着 5000
netstat -ano | findstr :5000
# 输出:TCP    0.0.0.0:5000    LISTENING    1234
# 杀进程
taskkill /PID 1234 /F
```

**macOS / Linux 排查：**
```bash
lsof -i :5000
# 杀掉对应 PID
kill -9 <PID>
```

**或者直接换端口：**
```bash
ASPNETCORE_URLS=http://localhost:5050 dotnet run
```

---

### ⚠️ Q3：迁移失败 / `permission denied for schema public`

**症状：** `NpgsqlException: ERROR: permission denied for schema public`

**原因：** PostgreSQL 15+ 默认 `public` schema 不再给普通用户写权限。

**解决 A（快速）：** 用 superuser（我们默认就是 `postgres` 用户，权限够）。

**解决 B（生产）：** 显式授权：
```sql
psql -h localhost -U postgres -d dddjnet
GRANT ALL ON SCHEMA public TO postgres;
```

---

### ⚠️ Q4：Scalar 404 Not Found

**症状：** 访问 `http://localhost:5000/scalar` 显示 404。

**原因：** Scalar 只在 **Development** 环境挂载。

**解决：**
```bash
# 确认环境变量
echo $ASPNETCORE_ENVIRONMENT
# 应当是 Development
# 没设的话:
ASPNETCORE_ENVIRONMENT=Development dotnet run
```

另外确认你访问的是 `/scalar`（不是 `/swagger`、不是 `/scalar/` 末尾斜杠）。

---

### ⚠️ Q5：`dotnet test` 报 "Test host process failed"

**症状：** 跑测试时 EF Core 找不到 `design-time DbContext`。

**解决：**
```bash
# 还原 + 重新构建
dotnet restore
dotnet build
dotnet test
```

---

### ⚠️ Q6：改了领域代码，API 没生效

DDDJNet 是分层架构，改完 `Domain` 项目后必须重编：

```bash
cd ../..        # 回到仓库根
dotnet build
cd src/DDDJNet.Api
dotnet run
```

或者更暴力（在仓库根）：

```bash
dotnet clean && dotnet build && dotnet run --project src/DDDJNet.Api
```

---

### ⚠️ Q7：想换数据库（SQLite / SQL Server / MySQL）

DDDJNet 通过依赖倒置设计，换库只动 Infrastructure：

1. `src/DDDJNet.Infrastructure.csproj` 换 EF Core Provider 包
2. `src/DDDJNet.Infrastructure/DependencyInjection.cs` 把 `UseNpgsql()` 换成 `UseSqlite()` / `UseSqlServer()`
3. 改 `appsettings.json` 连接串
4. `Domain` / `Application` / `Api` **一行都不用动** ✅

具体步骤见上面的"无 Docker 备选方案"一节。

---

### ⚠️ Q8：`dotnet build` 警告 `NU1605: Detected package downgrade`

**症状：** 还原时提示某些包要降级。

**原因：** 通常是 .NET SDK 版本不对。

**解决：**
```bash
dotnet --list-sdks
# 应看到 10.0.x，没有的话去 https://dotnet.microsoft.com/download/dotnet/10.0 下载
```

---

### ⚠️ Q9：macOS `Unable to load shared library 'npgsql'`

**症状：** macOS 上启动报 `DllNotFoundException: libssl`。

**解决：**
```bash
brew install openssl
# 链接
brew link --force openssl
# 或者在 .zshrc / .bashrc 加
export DYLD_LIBRARY_PATH=/opt/homebrew/opt/openssl@3/lib:$DYLD_LIBRARY_PATH
```

---

### ⚠️ Q10：Windows WSL2 慢 / Postgres 起不来

**症状：** `docker compose up` 后 Postgres 起不来，或者跑得很慢。

**解决：**
1. 打开 Docker Desktop → Settings → Resources → WSL Integration
2. 确认已启用你的 WSL 发行版（Ubuntu / Debian）
3. 把项目代码放在 WSL 文件系统里（`\\wsl$\Ubuntu\home\xxx\DDDJNet`），**不要**放在 Windows 的 `C:\Users\xxx\DDDJNet`（跨文件系统 IO 慢 10 倍）

---

## 🚀 Aspire 编排启动

DDDJNet 仓库已经带好 `DDDJNet.AppHost`，它用 **.NET Aspire 13** 做服务编排（Postgres + API + Redis + ...）。

### 1. 启动 Aspire Dashboard

```bash
cd src/DDDJNet.AppHost
dotnet run
```

打开 <http://localhost:15000>，看到 Dashboard 界面。

### 2. 把 API 注册到 Aspire

打开 `src/DDDJNet.AppHost/Program.cs`，把示例代码取消注释：

```csharp
var postgres = builder.AddPostgres("postgres")
    .WithDataVolume()
    .AddDatabase("dddjnet");

var api = builder.AddProject<Projects.DDDJNet_Api>("api")
    .WithReference(postgres)
    .WithExternalHttpEndpoints();
```

重新 `dotnet run` —— Dashboard 里会出现 `postgres` 和 `api` 两个资源。

### 3. 启用服务发现 + 自动注入连接串

Aspire 会自动把 `ConnectionStrings__postgres` 注入到 API 的环境变量。**所以你不用改 `appsettings.json`**——Aspire 跑时优先用环境变量。

### 4. 看分布式 Trace

随便发一个 `POST /api/v1/orders`，切到 Dashboard 的 **Traces** 标签，能看到完整的端到端调用链：

```
POST /api/v1/orders
├─ CreateOrderHandler.Handle              (MediatR dispatch)
│  ├─ ICustomerRepository.GetByIdAsync
│  ├─ IProductRepository.GetByIdAsync
│  ├─ Order.Place (聚合根方法)
│  └─ DbContext.SaveChangesAsync
│     ├─ DomainEventDispatchInterceptor    (进程内事件)
│     └─ OutboxSaveChangesInterceptor      (集成事件入箱)
└─ OrderPlacedEventHandler.Handle          (订阅方)
```

### 5. 加更多服务

把 Redis、RabbitMQ、Kafka 一键加进编排：

```csharp
var redis = builder.AddRedis("redis");
var rabbit = builder.AddRabbitMQ("rabbit");

api.WithReference(redis)
   .WithReference(rabbit);
```

---

## 🌿 第一次提交 PR 指南

> 给第一次参与 DDDJNet 贡献的同学。完整版看 [CONTRIBUTING-GUIDE.md](./CONTRIBUTING-GUIDE.md)。

### 适合新手的 PR 类型

按"上手难度"从低到高：

| 难度 | 类型 | 例子 |
|------|------|------|
| ⭐ | 错别字 / 翻译润色 | 文档里 "帳號" → "账号" |
| ⭐ | 添加 / 改进测试 | 给 `Money.Add` 补一个边界测试 |
| ⭐⭐ | 修小 Bug | 修复某个报错信息的中文翻译 |
| ⭐⭐ | 文档补充 | 翻译 README 到英文 / 给某章加图 |
| ⭐⭐⭐ | 新增小功能 | 给 `Order` 加一个 `GetDaysOld()` 方法 |
| ⭐⭐⭐⭐ | 加新的 Bounded Context | 跟着 [TUTORIAL-PAYMENT.md](./TUTORIAL-PAYMENT.md) 加个 Payment |
| ⭐⭐⭐⭐⭐ | 重构架构 | 引入 Wolverine 替换 MediatR |

### 1. Fork & Clone

1. 打开 https://github.com/DDDJNet/DDDJNet
2. 右上角点 **Fork** → 选你账号
3. Clone 你账号下的仓库：
   ```bash
   git clone https://github.com/<你的用户名>/DDDJNet.git
   cd DDDJNet
   git remote add upstream https://github.com/DDDJNet/DDDJNet.git
   ```

### 2. 切分支 & 改代码

```bash
# 同步上游
git fetch upstream
git checkout main
git rebase upstream/main

# 切功能分支
git checkout -b docs/typo-fixes
# 改代码...
```

### 3. 跑检查

```bash
dotnet build
dotnet test
dotnet format --verify-no-changes    # 格式必须零 diff
```

### 4. 提交

```bash
git add <改过的文件>
git commit -m "docs: 修复 README 中的错别字"
# 推送
git push origin docs/typo-fixes
```

### 5. 开 PR

1. 打开你账号下的 GitHub 仓库页面
2. 会自动提示 "Compare & pull request"
3. 标题遵循 Conventional Commits（如 `docs: 修复错别字`）
4. 描述里贴：
   - 这次改了什么
   - 为什么改
   - 关联的 Issue（如果有，写 `Closes #123`）
5. 点 **Create pull request**

### 6. 等 Review

- 核心维护者会在 1-3 个工作日内 review
- 可能提修改建议，按建议改完 `git push` 即可（PR 会自动更新）
- 通过后会自动 squash merge

### 第一次贡献前必读清单

- [ ] 看过 [CONTRIBUTING-GUIDE.md](./CONTRIBUTING-GUIDE.md)
- [ ] 知道 DDD 分层纪律（领域层零依赖）
- [ ] 跑通 `dotnet build` + `dotnet test` 零警告
- [ ] public 成员都有中文 XML 注释
- [ ] 提交信息符合 Conventional Commits

---

## ⏭️ 下一步该干嘛？

🎉 跑通到这里，你已经能：

- ✅ 在 Windows / macOS / Linux 上启动 DDDJNet
- ✅ 用 Docker / 本机 PostgreSQL / SQLite / 云端 Neon 多条路启动数据库
- ✅ 启动 Aspire Dashboard 看分布式调用链
- ✅ 用 curl 走完"客户→商品→库存→订单"完整业务流
- ✅ 体验领域事件自动派发
- ✅ 体验状态机 + Result 模式 + 409 错误码
- ✅ 体验第二个 Bounded Context（优惠券）
- ✅ 跑通 50+ 单元测试
- ✅ 提第一个 PR

接下来推荐两条路：

| 你的目标 | 下一步 |
|---------|--------|
| 想给框架加业务模块（支付/物流/通知） | 📘 [TUTORIAL-PAYMENT.md](./TUTORIAL-PAYMENT.md) — 30 分钟加一个 Payment BC |
| 想给已有应用加多租户 | 🏢 [TUTORIAL-MULTI-TENANT.md](./TUTORIAL-MULTI-TENANT.md) — 15 分钟接入 HeaderTenantResolver |
| 想用 AI 自动生成领域代码 | 🤖 [TUTORIAL-MCP.md](./TUTORIAL-MCP.md) — 5 分钟配置 DDDJNet MCP Server |
| 想深入理解为什么这样设计 | 📐 [ARCHITECTURE.md](./ARCHITECTURE.md) — 每一层的"为什么" |
| 想看设计模式全集 | 🎨 [PATTERNS.md](./PATTERNS.md) — 规约/Saga/Outbox 怎么用 |
| 想拆成独立微服务 | 🌐 [MICROSERVICES.md](./MICROSERVICES.md) — Docker Compose 编排 |
| 想知道和同类框架对比 | ⚖️ [COMPARISON.md](./COMPARISON.md) — DDDJNet vs ABP / Furion / Marten |
| 想看术语解释 | 📖 [GLOSSARY.md](./GLOSSARY.md) — DDD / 微服务 / .NET 术语速查 |
| 想看未来规划 | 🗺️ [ROADMAP.md](./ROADMAP.md) — v1.0 / v1.1 / v2.0 路线图 |
| 想贡献代码 | 🤝 [CONTRIBUTING-GUIDE.md](./CONTRIBUTING-GUIDE.md) — 完整贡献指南 |

---

## 🏗️ 架构图

### 整体分层

```
                ┌──────────────────────────────────────────────┐
                │                  Client (curl/浏览器)         │
                └─────────────────────┬────────────────────────┘
                                      │ HTTP/JSON
                ┌─────────────────────▼────────────────────────┐
                │              DDDJNet.Api (.NET 10)          │
                │  ┌─────────────┐  ┌────────────┐ ┌────────┐  │
                │  │ Scalar UI   │  │ Endpoints  │ │ Middle │  │
                │  │ /scalar     │  │  Minimal   │ │  ware  │  │
                │  └─────────────┘  │    API     │ └────────┘  │
                │                   └─────┬──────┘             │
                └─────────────────────────┼────────────────────┘
                                          │ MediatR (ISender)
                ┌─────────────────────────▼────────────────────┐
                │         DDDJNet.Application                   │
                │  Commands/Queries ── Behaviors ── Validators │
                │  (Logging → Validation → UnhandledException) │
                └─────────────────────────┬────────────────────┘
                                          │ 依赖接口(IPaymentRepository 等)
                ┌─────────────────────────▼────────────────────┐
                │            DDDJNet.Domain (纯 C#,无依赖)      │
                │  ┌────────┐ ┌────────┐ ┌──────┐ ┌────────┐  │
                │  │ Order  │ │Product │ │Coupon│ │Payment│  │
                │  │(聚合根) │ │(实体)  │ │(聚合)│ │(待加) │  │
                │  └────┬───┘ └────────┘ └──────┘ └────────┘  │
                │       │                                       │
                │  DomainEvent / IntegrationEvent(→Outbox)     │
                └─────────────────────────┬────────────────────┘
                                          │ EF Core 映射 + 仓储实现
                ┌─────────────────────────▼────────────────────┐
                │       DDDJNet.Infrastructure                   │
                │  ┌──────────┐ ┌──────────┐ ┌───────────────┐  │
                │  │ EF Core  │ │ Outbox   │ │ OpenTelemetry │  │
                │  │ 拦截器   │ │ Processor│ │  + Serilog    │  │
                │  └────┬─────┘ └──────────┘ └───────────────┘  │
                └─────────┼────────────────────────────────────┘
                          │ Npgsql
                ┌─────────▼────────────────────────────────────┐
                │             PostgreSQL 17                      │
                │   Customers / Products / Orders / Inventory   │
                │   Coupons / CouponClaims / OutboxMessages     │
                └──────────────────────────────────────────────┘
```

### 一次"下单"请求的内部旅程

```
HTTP POST /api/v1/orders
  │
  ├─► ExceptionHandlingMiddleware      (兜底异常 → 500)
  ├─► TenantResolutionMiddleware        (解析 X-Tenant-Id 头)
  ├─► OrderEndpoints.MapPost("/")       (Minimal API 路由)
  │    └─► ISender.Send(CreateOrderCommand)
  │         │
  │         ├─► LoggingBehavior          (结构化日志)
  │         ├─► ValidationBehavior       (FluentValidation)
  │         └─► CreateOrderCommandHandler
  │              │
  │              ├─► IOrderRepository.GetByIdAsync(customerId)
  │              ├─► IProductRepository.GetByIdsAsync(...)
  │              ├─► Order.Place(...)     ← 聚合根校验不变量
  │              │     └─► RaiseDomainEvent(OrderPlacedEvent)
  │              ├─► IOrderRepository.AddAsync(order)
  │              └─► DbContext.SaveChangesAsync()
  │                   │
  │                   ├─► OutboxSaveChangesInterceptor  (集成事件入 Outbox 表)
  │                   └─► DomainEventDispatchInterceptor (领域事件 MediatR 发布)
  │                        └─► OrderPlacedEventHandler.Handle(...)
  │                             └─► 控制台打印 "🎉 订单已下单!"
  │
  └─► 201 Created + OrderDto
```

---

## 🎉 收尾

到这里，你已经完成了：

| 里程碑 | 状态 |
|--------|------|
| 环境检查（.NET 10 / Docker / IDE） | ✅ |
| 跨平台工具链准备（Win/Mac/Linux） | ✅ |
| 克隆 + 还原依赖 | ✅ |
| 多条路启动 PostgreSQL（Docker / 本机 / SQLite / Neon） | ✅ |
| 启动 API + 自动迁移 | ✅ |
| Scalar API 文档 | ✅ |
| 端到端下单（领域事件触发） | ✅ |
| 状态机 + 409 错误体验 | ✅ |
| 第二个 Bounded Context（优惠券） | ✅ |
| Aspire Dashboard 分布式追踪 | ✅ |
| 50+ 单元测试 | ✅ |
| 常见错误排查清单 | ✅ |
| 第一次 PR 提交指南 | ✅ |
| 架构图 + 时序图理解 | ✅ |

**下一步：打开 [TUTORIAL.md](./TUTORIAL.md) 找到你最感兴趣的教程，或者直接跟着 [TUTORIAL-PAYMENT.md](./TUTORIAL-PAYMENT.md) 给 DDDJNet 加一个 Payment 上下文！**

---

<div align="center">

⬅️ [返回 README](../README.md) · 📘 [教程总目录 TUTORIAL.md](./TUTORIAL.md) · 📐 [架构详解 ARCHITECTURE.md](./ARCHITECTURE.md)

**玩得开心！遇到问题欢迎提 Issue 💬**

</div>
