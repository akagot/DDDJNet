<div align="center">

# 🛡️ DDDJNet 安全最佳实践

### 一篇把"认证 / 授权 / 漏洞 / 容器安全"讲透的文章

</div>

---

> **一句话定位**：默认安全的 .NET 服务——OAuth2.1 + JWT + mTLS + 容器加固，一篇全搞定。

---

## 📑 目录

- [1. 安全原则：零信任 + 默认安全](#1-安全原则零信任--默认安全)
- [2. OAuth 2.1 + OIDC 认证](#2-oauth-21--oidc-认证)
- [3. JWT 验证完整方案](#3-jwt-验证完整方案)
- [4. API Key / Rate Limiting](#4-api-key--rate-limiting)
- [5. mTLS / Service Mesh](#5-mtls--service-mesh)
- [6. Secrets 管理（Vault / KMS）](#6-secrets-管理vault--kms)
- [7. 容器安全（Distroless + Trivy）](#7-容器安全distroless--trivy)
- [8. OWASP API Top 10 防御](#8-owasp-api-top-10-防御)
- [9. 安全审计清单（50 项）](#9-安全审计清单50-项)
- [10. 反模式（千万别这么干）](#10-反模式千万别这么干)
- [11. 参考链接](#11-参考链接)

---

## 1. 安全原则：零信任 + 默认安全

### 1.1 零信任三大原则

| 原则 | 含义 |
|------|------|
| **Never Trust, Always Verify** | 每个请求都验证身份和权限,无论来自内网还是外网 |
| **Least Privilege** | 给最小权限,需要时再升级 |
| **Assume Breach** | 假设已经被攻破,做"爆炸半径"控制 |

### 1.2 默认安全 7 条

```csharp
// 1) 强制 HTTPS
app.UseHttpsRedirection();
app.UseHsts();

// 2) 安全响应头
app.Use(async (ctx, next) =>
{
    ctx.Response.Headers.Append("X-Content-Type-Options", "nosniff");
    ctx.Response.Headers.Append("X-Frame-Options", "DENY");
    ctx.Response.Headers.Append("Referrer-Policy", "no-referrer");
    ctx.Response.Headers.Append("Permissions-Policy",
        "geolocation=(), microphone=(), camera=()");
    await next();
});

// 3) CORS 白名单(不要用 *)
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
    .WithOrigins("https://app.dddjnet.com", "https://admin.dddjnet.com")
    .AllowCredentials()
    .WithMethods("GET", "POST", "PUT", "DELETE")));

// 4) 限流(防暴力 + 防 DDoS)
builder.Services.AddRateLimiter(o => o
    .AddFixedWindowLimiter("default", l => l.PermitLimit = 100));

// 5) 关闭不必要特性
builder.Services.Configure<RouteOptions>(o => o.LowercaseUrls = true);

// 6) 错误信息脱敏(不要泄漏 stack trace)
if (!app.Environment.IsDevelopment())
    app.UseExceptionHandler("/error");  // 统一错误页

// 7) 日志脱敏(身份证/手机号/密码)
```

---

## 2. OAuth 2.1 + OIDC 认证

### 2.1 OAuth 2.1 简化流程

```
┌──────────┐                              ┌──────────┐
│  用户    │  ── 1. 登录 ──►              │  客户端  │
└──────────┘                              └──────────┘
                                                │
                                                │ 2. 跳到 IdP (Authorization Code + PKCE)
                                                ▼
                                          ┌──────────┐
                                          │   IdP    │  ←── 推荐: Keycloak / Auth0 / Microsoft Entra ID
                                          │ (授权)   │
                                          └──────────┘
                                                │
                                                │ 3. 返回 code
                                                ▼
                                          ┌──────────┐
                                          │ 客户端   │
                                          │ 换 token │
                                          └──────────┘
                                                │
                                                │ 4. access_token + refresh_token
                                                ▼
                                          ┌──────────┐
                                          │  你的    │
                                          │ API 服务 │
                                          └──────────┘
```

### 2.2 DDDJNet 集成 OIDC

```csharp
// Program.cs
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.Authority = "https://idp.dddjnet.com";
        opt.Audience  = "dddjnet-api";
        opt.RequireHttpsMetadata = true;
        
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer           = true,
            ValidateAudience         = true,
            ValidateLifetime         = true,
            ValidateIssuerSigningKey = true,
            ClockSkew                = TimeSpan.FromSeconds(30),
        };
    });

builder.Services.AddAuthorization(opt =>
{
    opt.AddPolicy("AdminOnly", p => p.RequireRole("admin"));
    opt.AddPolicy("TenantScoped", p => p
        .RequireClaim("tenant_id")
        .RequireAuthenticatedUser());
});

app.UseAuthentication();
app.UseAuthorization();
```

### 2.3 端点授权

```csharp
app.MapGet("/api/v1/admin/users", ListUsers)
   .RequireAuthorization("AdminOnly");

app.MapGet("/api/v1/orders", GetOrders)
   .RequireAuthorization("TenantScoped");
```

---

## 3. JWT 验证完整方案

### 3.1 验证清单

| 检查项 | 必做 |
|--------|------|
| 签名验证（公钥 + 算法） | ✅ |
| 过期时间（`exp`） | ✅ |
| 签发者（`iss`） | ✅ |
| 受众（`aud`） | ✅ |
| NotBefore（`nbf`） | ✅ |
| ClockSkew | ≤ 30s |
| 算法白名单（不允许 `none`） | ✅ |
| JWKS 缓存 + 定期刷新 | ✅ |

### 3.2 .NET 9+ 新写法（更安全）

```csharp
// 用 JsonWebTokenHandler 替代旧 JwtSecurityTokenHandler
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.MapInboundClaims = false;  // 不自动 map 到旧 claim 名
        opt.TokenHandlers.Clear();
        opt.TokenHandlers.Add(new JsonWebTokenHandler { MapInboundClaims = false });
    });
```

### 3.3 自包含 JWT（Service-to-Service）

```csharp
// 内部服务调用,签发短期 token
var creds = new SigningCredentials(rsaKey, SecurityAlgorithms.RsaSha256);
var jwt = new JwtSecurityToken(
    issuer:   "dddjnet.ordering",
    audience: "dddjnet.inventory",
    claims:   new[] { new Claim("scope", "inventory:decrement") },
    notBefore: DateTime.UtcNow,
    expires:   DateTime.UtcNow.AddMinutes(5),
    signingCredentials: creds);
var token = new JwtSecurityTokenHandler().WriteToken(jwt);
```

---

## 4. API Key / Rate Limiting

### 4.1 三种限流策略

| 策略 | 适用 | 算法 |
|------|------|------|
| **固定窗口** | 简单配额 | `Count requests in N seconds` |
| **滑动窗口** | 平滑限流 | `Count requests in last N seconds` |
| **令牌桶** | 突发流量 | `Refill R tokens/sec, max B` |

### 4.2 DDDJNet 的限流

```csharp
// DDDJNet.Api/Common/RateLimitingExtensions.cs 已内置
builder.Services.AddRateLimiter(options =>
{
    // 全局令牌桶: 100 req/s, 突发 200
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(ctx =>
        RateLimitPartition.GetTokenBucketLimiter(
            partitionKey: ctx.User.Identity?.Name ?? ctx.Connection.RemoteIpAddress?.ToString() ?? "anonymous",
            factory: _ => new TokenBucketRateLimiterOptions
            {
                TokenLimit = 200,
                ReplenishmentPeriod = TimeSpan.FromSeconds(1),
                TokensPerPeriod = 100,
                QueueLimit = 0,
            }));

    // 写操作严格限流
    options.AddPolicy("write", httpContext =>
    {
        if (HttpMethods.IsPost(httpContext.Request.Method) ||
            HttpMethods.IsPut(httpContext.Request.Method))
        {
            return RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: httpContext.User.Identity?.Name ?? "anonymous",
                factory: _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 10,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0,
                });
        }
        return RateLimitPartition.GetNoLimiter("anonymous");
    });
});
```

### 4.3 分布式限流（Redis）

```csharp
// 多实例时用 Redis 协调
builder.Services.AddRateLimiter(options =>
{
    options.AddRedisFixedWindowLimiter("distributed", opt =>
    {
        opt.ConnectionMultiplexerFactory = () =>
            ConnectionMultiplexer.Connect(redisConnStr);
        opt.PermitLimit = 1000;
        opt.Window = TimeSpan.FromMinutes(1);
    });
});
```

---

## 5. mTLS / Service Mesh

### 5.1 为什么需要 mTLS

服务网格内部,默认是"明文 HTTP",任何人能抓包。**mTLS = 双向 TLS 认证**,所有内部通信加密。

### 5.2 Istio/Linkerd 接入（零代码改动）

```yaml
# istio.yaml
apiVersion: security.istio.io/v1beta1
kind: PeerAuthentication
metadata:
  name: default
spec:
  mtls:
    mode: STRICT  # 强制所有内部通信 mTLS
```

### 5.3 自建 mTLS（K8s + cert-manager）

```yaml
# Certificate.yaml
apiVersion: cert-manager.io/v1
kind: Certificate
metadata:
  name: ordering-service-cert
spec:
  secretName: ordering-tls
  dnsNames:
    - ordering.dddjnet.svc.cluster.local
  issuerRef:
    name: ca-issuer
    kind: Issuer
```

应用代码里：

```csharp
builder.WebHost.ConfigureKestrel(opt =>
{
    opt.ConfigureHttpsDefaults(o =>
    {
        o.ServerCertificate = certProvider.GetCertificate();
    });
});
```

---

## 6. Secrets 管理（Vault / KMS）

### 6.1 三大原则

1. **永远不在代码 / 配置里写明文**（包括 appsettings.json、Git 仓库）
2. **用环境变量 / Secret / Vault 注入**
3. **Secret 轮转 + 审计**

### 6.2 K8s Secret + SealedSecrets

```bash
# 创建 Secret
kubectl create secret generic ordering-db \
  --from-literal=connection='Host=db;Username=order;Password=xxx' \
  --dry-run=client -o yaml | kubeseal -o yaml > sealed-secret.yaml

# Git 提交 sealed-secret.yaml(加密后)
# 部署时由 SealedSecrets Controller 解密
```

### 6.3 HashiCorp Vault 集成

```csharp
// Program.cs
builder.Configuration.AddVaultServer(opt =>
{
    opt.Address = "https://vault.dddjnet.com";
    opt.MountPoint = "secret";
    opt.RoleName = "dddjnet-ordering";
});

// 用法
var dbConn = builder.Configuration["Data:Ordering:Connection"];
// ↑ 启动时从 Vault 拉取,内存中解密
```

### 6.4 运行时 Secret 轮转

```csharp
// 后台每 5 分钟刷新 Token
public class SecretRefresher : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            await vault.RenewTokenAsync();
            await Task.Delay(TimeSpan.FromMinutes(5), ct);
        }
    }
}
```

---

## 7. 容器安全（Distroless + Trivy）

### 7.1 多阶段构建 + Distroless 镜像

```dockerfile
# docker/api.Dockerfile
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src
COPY . .
RUN dotnet publish -c Release -o /app --no-restore

# 运行时用 Distroless(无 shell,无包管理器)
FROM gcr.io/distroless/dotnet-debian12:nonroot
WORKDIR /app
COPY --from=build /app .
USER 1001  # 非 root
EXPOSE 8080
ENTRYPOINT ["dotnet", "DDDJNet.Api.dll"]
```

> Distroless 镜像体积比 Alpine 还小 **40%**，且无 shell **减少 90% 攻击面**。

### 7.2 镜像扫描（Trivy）

```bash
# 本地扫描
trivy image dddjnet/api:v1.0.0

# 严重等级:CRITICAL / HIGH / MEDIUM / LOW / UNKNOWN
# 设置 CI 门禁:CRITICAL > 0 → 失败
```

GitHub Actions 集成：

```yaml
- name: Trivy scan
  uses: aquasecurity/trivy-action@master
  with:
    image-ref: dddjnet/api:${{ github.sha }}
    severity: 'CRITICAL,HIGH'
    exit-code: '1'  # 有漏洞则失败
```

### 7.3 运行时安全（Falco）

```yaml
# 检测异常行为:容器内执行 shell、读取 /etc/shadow
- rule: Terminal shell in container
  desc: A shell was spawned inside a container
  condition: >
    spawned_process and container and
    proc.name in (bash, sh, zsh)
  output: Shell spawned in container
  priority: WARNING
```

---

## 8. OWASP API Top 10 防御

| # | 风险 | 防御 |
|---|------|------|
| **API1** | BOLA（对象级授权） | **每个端点都校验** `resource.OwnerId == user.Id` |
| **API2** | 认证失效 | OAuth 2.1 + 短期 token + Refresh Token Rotation |
| **API3** | BOPLA（属性级授权） | DTO 分层（`OrderDtoForCustomer` / `OrderDtoForAdmin`） |
| **API4** | 资源消耗 | 限流 + 分页限制 + payload 大小限制 |
| **API5** | 功能级授权 | 显式声明 `RequireAuthorization("AdminOnly")` |
| **API6** | Server-Side Request Forgery | **白名单** 允许的 URL；不接用户输入 URL |
| **API7** | 安全配置错误 | `dotnet list package --vulnerable` CI 门禁 |
| **API8** | 注入（SQL/NoSQL/LDAP） | EF Core 参数化；**禁用字符串拼接 SQL** |
| **API9** | 资产管理 | API 版本控制 + Sunset Header + 文档 |
| **API10** | 日志不足 | 集中式日志（Seq / Loki）+ 安全告警 |

### BOLA 示例（必须修）

```csharp
// ❌ 反例:直接返回用户请求的对象
app.MapGet("/api/v1/orders/{id}", async (Guid id, AppDbContext db) =>
    await db.Orders.FindAsync(id));  // 💥 任何用户能看任何订单!

// ✅ 正确:校验所有权
app.MapGet("/api/v1/orders/{id}", async (
    Guid id, ClaimsPrincipal user, AppDbContext db) =>
{
    var order = await db.Orders.FindAsync(id);
    if (order is null) return Results.NotFound();
    
    // ⭐ BOLA 防护
    if (order.CustomerId.ToString() != user.FindFirstValue("sub"))
        return Results.Forbid();
    
    return Results.Ok(order);
});
```

---

## 9. 安全审计清单（50 项）

### 9.1 认证授权（10 项）

- [ ] 所有端点都要求认证（除非显式 AllowAnonymous）
- [ ] JWT 验证 5 件事全部启用（签名/exp/iss/aud/nbf）
- [ ] 密码用 `BCrypt` / `Argon2`，**不存明文**
- [ ] Refresh Token Rotation
- [ ] 多因素认证（MFA）支持
- [ ] 失败登录限流（防爆破）
- [ ] 登出后 Token 立即失效（黑名单 / 短 TTL）
- [ ] 服务间调用用 Client Credentials
- [ ] 角色 / 权限集中管理（不用散落代码）
- [ ] 审计日志（谁、什么时候、做了什么）

### 9.2 输入验证（10 项）

- [ ] 所有 DTO 用 FluentValidation 验证
- [ ] SQL 全部参数化（EF Core 默认，但小心 `FromSqlRaw`）
- [ ] JSON 反序列化限制大小（防 OOM）
- [ ] 文件上传限制类型 + 大小
- [ ] URL / Redirect 域名白名单
- [ ] HTML 输出编码（防 XSS）
- [ ] HTTP Header 防 CRLF 注入
- [ ] 不直接 eval 用户输入
- [ ] JSON 字段白名单（防 Prototype Pollution）
- [ ] 用户上传文件存对象存储 + 防病毒扫描

### 9.3 数据保护（10 项）

- [ ] HTTPS 全站强制 + HSTS
- [ ] 敏感字段加密存储（身份证、银行卡）
- [ ] 日志脱敏（**永远不要**打印密码）
- [ ] 备份加密 + 异地容灾
- [ ] GDPR / 个保法合规
- [ ] 删除时硬删（不留临时文件）
- [ ] 数据库连接用 SSL
- [ ] 不在 URL 里放敏感信息（用 POST + Body）
- [ ] API Key 不进 Git
- [ ] Secret 轮转机制

### 9.4 基础设施（10 项）

- [ ] 容器以非 root 用户运行
- [ ] 镜像扫描（Trivy）CRITICAL 漏洞 = 0
- [ ] K8s Pod Security Standards = `restricted`
- [ ] Network Policy 限制 Pod 间通信
- [ ] mTLS 服务间通信
- [ ] WAF / DDoS 防护
- [ ] Secrets 走 Vault / KMS
- [ ] 镜像签名（cosign）
- [ ] SLSA Level 3 供应链安全
- [ ] 漏洞响应团队 / 流程

### 9.5 监控响应（10 项）

- [ ] SIEM 集中日志
- [ ] 异常登录告警
- [ ] 大量 4xx/5xx 告警
- [ ] Outbox 死信告警
- [ ] 限流触发告警
- [ ] 资源使用异常告警
- [ ] 定期渗透测试
- [ ] 事件响应 Runbook
- [ ] 备份恢复演练
- [ ] 安全培训（团队每季度 1 次）

---

## 10. 反模式（千万别这么干）

| ❌ 反模式 | 💥 后果 | ✅ 正确做法 |
|----------|--------|------------|
| 密码明文存 DB | 数据泄露后全员裸奔 | `BCrypt.HashPassword()` |
| JWT 不验签 | 任何人伪造 token | 严格 `TokenValidationParameters` |
| 长期 access_token（30 天） | 泄露后无法快速撤销 | access_token ≤ 15 分钟 |
| 把密钥 commit 到 Git | 数据库密码泄露 | Vault / K8s Secret / 环境变量 |
| CORS `*` + credentials | CSRF 攻击 | 显式白名单 |
| 不用 mTLS | 内网抓包就能拿到数据 | Service Mesh / mTLS |
| 捕获异常打印到日志 | 日志里全是 stack trace + 用户数据 | 脱敏 + 结构化 |
| SQL 字符串拼接 | 注入 | EF Core / Dapper 参数化 |
| 自己实现加密算法 | 漏洞百出 | `BCrypt.Net-Next` / `AES-GCM` |
| 把 stack trace 返回给客户端 | 泄漏内部结构 | 生产环境用 ProblemDetails |
| 不用限流 | 被刷爆 | 网关层 + 应用层双重限流 |
| 镜像以 root 跑 | 容器逃逸风险 | USER 1001 + Distroless |

---

## 11. 参考链接

- 📘 [OWASP API Security Top 10 (2023)](https://owasp.org/API-Security/editions/2023/)
- 📘 [Microsoft .NET 安全最佳实践](https://learn.microsoft.com/dotnet/standard/security/)
- 📘 [Auth0 - OAuth 2.1 简化指南](https://auth0.com/blog/oauth-2-1-and-whats-new/)
- 📘 [.NET Rate Limiting](https://learn.microsoft.com/aspnet/core/performance/rate-limit)
- 📘 [HashiCorp Vault](https://www.vaultproject.io/)
- 📘 [Trivy 镜像扫描](https://trivy.dev/)
- 📘 [Distroless 镜像](https://github.com/GoogleContainerTools/distroless)
- 📘 [Falco 运行时安全](https://falco.org/)

---

<div align="center">

**安全不是事后修补，是从第一行代码开始的设计约束。** 🔒

[⬅️ 返回文档导航](./INDEX.md) · [📬 Outbox 模式](./OUTBOX.md) · [🏢 多租户指南](./MULTI-TENANCY.md)

</div>
