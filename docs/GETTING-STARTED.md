<div align="center">

# 🏃 DDDJNet 快速上手

从零到跑通的保姆级教程，喝杯咖啡的功夫就够了 ☕

</div>

---

## 🎒 你需要先准备这些

| 工具 | 版本要求 | 安装方式 |
|------|---------|---------|
| [.NET SDK](https://dotnet.microsoft.com/download) | **10.0 或更高** | 官网下载安装包，或用 `dotnet-install` 脚本 |
| [Docker](https://www.docker.com/) | 任意现代版本 | 用来一键跑 PostgreSQL，不想装也行（见下文） |
| 一个趁手的 IDE | — | VS Code / Rider / VS 2026 都行 |
| Git | 任意版本 | 用来克隆代码 |

> 💡 **没有 Docker？** 也可以本地装个 PostgreSQL 17，或者干脆改用 SQLite（需要把 `Infrastructure` 里的 Npgsql 包换掉，本教程默认走 Docker 路线）。

---

## 🚀 三步跑起来

### 第一步：克隆 & 还原依赖

```bash
git clone <你的仓库地址> DDDJNet
cd DDDJNet
dotnet restore
```

第一次还原会拉一堆 NuGet 包（MediatR、EF Core、Mapster 等），喝口水等一下就好。

### 第二步：启动 PostgreSQL

仓库根目录已经准备好了 `docker-compose.yml`，直接：

```bash
docker compose up -d
```

它会拉起一个 PostgreSQL 17 容器，端口 `5432`，用户名 `dddjnet`，密码 `dddjnet`，数据库 `dddjnet`。

✅ 验证启动成功：

```bash
docker compose ps
# 应该看到 postgres 容器 STATUS 是 Up
```

> 🔧 **想改连接串？** 编辑 [`src/DDDJNet.Api/appsettings.json`](../src/DDDJNet.Api/appsettings.json) 里的 `ConnectionStrings:Default`。

### 第三步：跑起来！

```bash
cd src/DDDJNet.Api
dotnet run
```

首次启动会**自动建表迁移**（因为 `appsettings.json` 里 `Database:AutoMigrate: true`）。
看到类似下面这行就说明起服务起来了：

```
Now listening on: http://localhost:5000
```

🎉 恭喜！你的 DDDJNet 已经跑起来了。

---

## 📖 打开 API 文档

DDDJNet 内置了 **Scalar** 交互式 API 文档（比 Swagger UI 颜值高得多）：

浏览器打开 👉 **http://localhost:5000/scalar**

你会看到一个漂亮的 API 列表，可以直接在网页里点"Send"发请求试。

---

## 🧪 端到端走一遍：下个订单

我们用 `curl` 走完整个流程：建客户 → 建商品 → 下单 → 查订单。

### 1. 创建客户

```bash
curl -X POST http://localhost:5000/api/v1/customers \
  -H "Content-Type: application/json" \
  -d '{
    "name": "小明",
    "email": "xiaoming@example.com",
    "province": "北京",
    "city": "北京市",
    "street": "朝阳区望京 SOHO"
  }'
```

响应（`customerId` 是随机的，记下来下一步用）：

```json
{
  "id": "8f1c...d3a2",
  "name": "小明",
  "email": "xiaoming@example.com",
  "address": { "province": "北京", "city": "北京市", "street": "朝阳区望京 SOHO" }
}
```

### 2. 创建商品

```bash
curl -X POST http://localhost:5000/api/v1/products \
  -H "Content-Type: application/json" \
  -d '{
    "name": "机械键盘",
    "sku": "KB-001",
    "price": 399,
    "currency": "CNY",
    "initialStock": 50
  }'
```

响应里同样有个 `id`，记下来。

### 3. 下单 🛒

把上面的 `customerId` 和 `productId` 填进来：

```bash
curl -X POST http://localhost:5000/api/v1/orders \
  -H "Content-Type: application/json" \
  -d '{
    "customerId": "<你的customerId>",
    "currency": "CNY",
    "lines": [
      { "productId": "<你的productId>", "quantity": 2 }
    ]
  }'
```

服务端控制台会立刻打印一行：

```
🎉 订单已下单！订单号: <OrderId>，客户: 小明，金额: 798 CNY
```

**这一行就是领域事件在工作**——`Order.RaiseDomainEvent(new OrderPlacedEvent(...))`，
被 `DomainEventDispatchInterceptor` 在 `SaveChanges` 时通过 MediatR 发布出去，
`OrderPlacedEventHandler` 接到后打印了这条日志。看，业务逻辑和副作用解耦得干干净净 ✨

### 4. 查订单

```bash
curl http://localhost:5000/api/v1/orders/<你的orderId>
```

或者列出一页订单：

```bash
curl "http://localhost:5000/api/v1/orders?page=1&size=20"
```

### 5. 改订单状态

```bash
# 把订单标记为已支付
curl -X PUT http://localhost:5000/api/v1/orders/<你的orderId>/status \
  -H "Content-Type: application/json" \
  -d '{ "status": "Paid" }'
```

再试一次同样的请求 —— 会得到 409：

```json
{
  "error": {
    "code": "order.invalid_transition",
    "description": "状态不能这么转"
  }
}
```

这就是 DDD 不变量守护 + Result 模式 + 自动 HTTP 映射三件套的威力。

---

## 🧪 跑单元测试

```bash
cd /path/to/DDDJNet
dotnet test
```

测试文件本身就是"如何使用框架"的活教材，强烈建议读一读：

- [`tests/DDDJNet.Tests/OrderAggregateTests.cs`](../tests/DDDJNet.Tests/OrderAggregateTests.cs) —— 订单聚合根怎么用、状态机怎么转
- [`tests/DDDJNet.Tests/ValueObjectAndProductTests.cs`](../tests/DDDJNet.Tests/ValueObjectAndProductTests.cs) —— 值对象相等性、库存扣减

---

## 🧩 加一个自己的业务模块

以"加一个优惠券模块"为例，照葫芦画瓢四步：

```
1. Domain         src/DDDJNet.Domain/Ordering/Coupons/
                   ├── Coupon.cs              （聚合根）
                   ├── CouponCode.cs          （值对象）
                   ├── ICouponRepository.cs   （仓储接口）
                   └── Events/CouponEvents.cs （领域事件）

2. Application    src/DDDJNet.Application/Ordering/Coupons/
                   ├── Commands/CreateCouponCommand.cs   (+ Handler + Validator)
                   ├── Queries/GetCouponQuery.cs
                   └── DTOs/CouponDto.cs

3. Infrastructure src/DDDJNet.Infrastructure/Persistence/
                   ├── Configurations/CouponConfiguration.cs
                   └── Repositories/CouponRepository.cs

4. Api            src/DDDJNet.Api/Endpoints/CouponEndpoints.cs
                   → 在 Program.cs 加一行 app.MapCouponEndpoints();
```

每层各司其职，新增模块不影响已有代码 —— 这就是 DDD 分层带来的可维护性红利。
想深入了解每层职责？看 [架构详解](./ARCHITECTURE.md) 📐

---

## 🛠️ 常见问题排查

### Q1：`dotnet run` 报 `connection refused` / 数据库连不上

- 检查 Docker 容器是否真起来了：`docker compose ps`
- 检查 `appsettings.json` 连接串里的主机/端口/账号密码是否和 `docker-compose.yml` 一致
- 实在不行，把 `Database:AutoMigrate` 临时关掉，先确认网络通不通

### Q2：迁移失败 `permission denied for schema`

PostgreSQL 用户权限不够，给 `dddjnet` 用户授予 schema 权限：

```sql
GRANT ALL ON SCHEMA public TO dddjnet;
```

### Q3：Scalar 页面 404

只有 **开发环境** 才挂载 Scalar。确认：

- 环境变量 `ASPNETCORE_ENVIRONMENT` 是 `Development`（默认就是）
- 你访问的是 `/scalar`（不是 `/scalar/`，也不是 `/swagger`）

### Q4：改了领域代码但跑测试报错

```bash
dotnet build            # 先确保整个解决方案编译通过
dotnet test             # 再跑测试
```

### Q5：想换个数据库（比如 SQLite / SQL Server）

1. 把 `Infrastructure.csproj` 里的 `Npgsql.EntityFrameworkCore.PostgreSQL` 换成对应 provider 包
2. 改 `DependencyInjection.cs` 里的 `UseNpgsql()` 为 `UseSqlite()` 等
3. 改连接串

**领域层、应用层、API 层一行都不用动** —— 这就是依赖倒置的红利 🎯

---

## 🎯 下一步该干嘛？

- 📐 [架构详解](./ARCHITECTURE.md) —— 深入理解每一层的设计哲学
- 🤝 [贡献指南](../CONTRIBUTING.md) —— 想给 DDDJNet 提 PR？看这里
- 📦 [更新日志](../CHANGELOG.md) —— 看看每个版本都加了啥
- 🧪 读测试代码 —— 框架的"使用说明书"

---

<div align="center">

⬅️ [返回 README](../README.md) · 📐 [架构详解](./ARCHITECTURE.md)

**玩得开心！遇到问题欢迎提 Issue 💬**

</div>
