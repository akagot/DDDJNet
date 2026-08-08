<div align="center">

# 🚀 DDDJNet

### **Domain-Driven Design, modernized for .NET 10.**

> Aggregate Roots · Outbox · CQRS · Aspire 13 · OpenTelemetry — batteries-included, zero anemic models.

[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/download/dotnet/10.0)
[![C# 14](https://img.shields.io/badge/C%23-14-239120?logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](./LICENSE)
[![Build Status](https://img.shields.io/github/actions/workflow/status/dddjnet/DDDJNet/ci.yml?branch=main&style=flat-square&label=CI)](https://github.com/dddjnet/DDDJNet/actions)
[![Coverage](https://img.shields.io/codecov/c/github/dddjnet/DDDJNet?style=flat-square&label=coverage)](https://codecov.io/gh/dddjnet/DDDJNet)
[![NuGet](https://img.shields.io/nuget/v/DDDJNet.svg?style=flat-square&label=nuget)](https://www.nuget.org/packages/DDDJNet)
[![NuGet Downloads](https://img.shields.io/nuget/dt/DDDJNet.svg?style=flat-square)](https://www.nuget.org/packages/DDDJNet)
[![GitHub Stars](https://img.shields.io/github/stars/dddjnet/DDDJNet?style=flat-square&logo=github)](https://github.com/dddjnet/DDDJNet/stargazers)
[![GitHub Forks](https://img.shields.io/github/forks/dddjnet/DDDJNet?style=flat-square&logo=github)](https://github.com/dddjnet/DDDJNet/network/members)
[![Contributors](https://img.shields.io/github/contributors/dddjnet/DDDJNet?style=flat-square)](https://github.com/dddjnet/DDDJNet/graphs/contributors)
[![PRs Welcome](https://img.shields.io/badge/PRs-welcome-brightgreen.svg?style=flat-square)](./CONTRIBUTING.md)
[![Discord](https://img.shields.io/badge/Discord-join-5865F2?logo=discord&logoColor=white&style=flat-square)](https://discord.gg/dddjnet)
[![Stars](https://img.shields.io/github/stars/dddjnet/DDDJNet?style=social)](https://github.com/dddjnet/DDDJNet)

[📚 Documentation](./docs/INDEX.md) · [🚀 Getting Started](./docs/GETTING-STARTED.md) · [🌍 中文文档](./README.md) · [⭐ Star](#-star-history)

</div>

---

## 🎯 Why DDDJNet?

**Stop fighting anemic domain models and spaghetti CQRS pipelines.**
DDDJNet is a **production-grade DDD + microservices framework for .NET 10** that handpicks the best
2025-2026 open-source components and bakes them in by default — so you focus on **business logic**,
not boilerplate.

> *"Domain-Driven Design is not mysticism. It's a way of writing code that stays close to business and survives change."*

| 🧱 Full DDD toolbox | ⚡ .NET 10 + Aspire 13 | 🛰️ Observability baked in |
|:---:|:---:|:---:|
| Aggregates, Value Objects, Specs, Smart Enums, Strongly-Typed Ids | LTS, C# 14 `field`, AOT-friendly, Aspire orchestration | OpenTelemetry traces, metrics, logs, health checks, Prometheus |

---

## 📑 Table of Contents

- [✨ What is DDDJNet?](#-what-is-dddjnet)
- [🏆 6 Reasons to Pick DDDJNet](#-6-reasons-to-pick-dddjnet)
- [🧩 Tech Stack (Best of 2025-2026)](#-tech-stack-best-of-2025-2026)
- [📐 Architecture at a Glance](#-architecture-at-a-glance)
- [🧠 Bounded Context Demos](#-bounded-context-demos)
- [🏃 30-Second Quick Start](#-30-second-quick-start)
- [🛠️ Framework Capability Map](#-framework-capability-map)
- [🧪 Run the Tests](#-run-the-tests)
- [📂 Project Structure](#-project-structure)
- [📚 Documentation](#-documentation)
- [🤝 Contributing & Community](#-contributing--community)
- [💖 Sponsors](#-sponsors)
- [⭐ Star History](#-star-history)
- [📄 License](#-license)
- [💌 Final Word](#-final-word)

---

## ✨ What is DDDJNet?

DDDJNet is a **batteries-included DDD server framework** for .NET 10, structured around the
classic Clean Architecture + DDD layered model, with first-class support for:

- **Domain building blocks** — `AggregateRoot<TId>`, `ValueObject`, `Entity`, `Enumeration<T>`,
  strongly-typed `Id<T>` records, `Specification<T>`, `DomainEvent`, `IntegrationEvent`.
- **Application layer** — `MediatR 12` Commands/Queries, pipeline behaviors (validation, logging,
  performance, unit-of-work), `FluentValidation 11`, `Mapster 7` mappings, `Result<T>` everywhere.
- **Infrastructure** — `EF Core 10` with `ComplexProperty` & JSON columns, interceptors, soft delete,
  optimistic concurrency, the **Outbox Pattern** for reliable event delivery.
- **Presentation** — Minimal APIs (REPR), Scalar interactive docs, global exception handling,
  problem-details responses.
- **Cross-cutting** — `ServiceDefaults` (Aspire-style) wires up OpenTelemetry traces/metrics/logs,
  health checks, service discovery, resilient HTTP, and structured logging in **one line**.
- **Orchestration** — `AppHost` project runs the whole stack via `.NET Aspire 13` with a beautiful
  dashboard, resource topology, and one-click run.

Inspired by [Furion](https://furion.net)'s minimalist philosophy and the
[eShopOnAspire](https://github.com/dotnet/eShop) reference architecture.

---

## 🏆 6 Reasons to Pick DDDJNet

| # | Why | What it means for you |
|:-:|-----|------------------------|
| 🧱 | **Full DDD toolbox** | `AggregateRoot`, `ValueObject`, `DomainEvent`, `IntegrationEvent`, `Specification`, `Enumeration`, strongly-typed Ids, `Result<T>` — all wired in, zero glue code. |
| ⚡ | **.NET 10 + C# 14 + Aspire 13** | `System.Threading.Lock`, UUIDv7, C# 14 `field` keyword, EF Core 10 `ComplexProperty`, AOT-friendly, Aspire orchestration with live dashboard. |
| 🛰️ | **Observability out-of-the-box** | OpenTelemetry Traces + Metrics + Logs, Prometheus `/metrics`, `/health/live` & `/health/ready`, Serilog with `TraceId` correlation — all auto-configured. |
| 🔌 | **Minimal registration** | One `AddApplication()` + one `AddInfrastructure()` and you have a fully working DDD API. Convention over configuration. |
| 🧪 | **Testability first** | Domain layer has **zero framework dependencies**, `Result` pattern, `ISystemClock` time abstraction, **80+ unit tests** in `DDDJNet.Tests`. |
| 📦 | **Microservice template** | Aspire `AppHost` + `ServiceDefaults` + 3 Bounded Contexts (Ordering / Inventory / Coupon) ready out-of-the-box — clone, run, learn. |

---

## 🧩 Tech Stack (Best of 2025-2026)

Every choice below is **best-in-class for its concern** in 2025-2026. No dead weight, no
abandoned libraries, no fashion choices — just the right tool for each job.

| Concern | Choice | Why this one |
|---------|--------|--------------|
| **Runtime** | .NET 10 | Nov-2025 LTS, perf & GC & JIT leaps, Native AOT ready |
| **Language** | C# 14 | `field` keyword, extension properties, partial constructors |
| **API** | Minimal API + REPR | Lighter than MVC, explicit endpoint-per-action |
| **Orchestration** | .NET Aspire 13 | Microsoft's de-facto standard for cloud-native apps |
| **Cross-cutting** | ServiceDefaults | Aspire-style "one-liner" integration shared across services |
| **CQRS** | MediatR 12 | Command/Query separation with pipeline behaviors |
| **Validation** | FluentValidation 11 | Fluent rules, no more `if` forests |
| **Mapping** | Mapster 7 | 4-10× faster than AutoMapper, less allocation |
| **ORM** | EF Core 10 | `ComplexProperty`, JSON columns, improved LeftJoin, AOT |
| **Database** | PostgreSQL 17 | JSONB, full-text search, vector, `pg_trgm` |
| **Event Bus** | Outbox Pattern (custom) | Transactional events, swappable to MassTransit / CAP / Wolverine |
| **Tracing** | OpenTelemetry 1.10 | Auto-instrumented for ASP.NET / HttpClient / EF Core |
| **Monitoring** | Prometheus + Grafana | `/metrics` endpoint, ready for scraping |
| **Resilience** | Polly v8 | `ResiliencePipeline` (retry + CB + rate-limit + timeout) |
| **Service Discovery** | `Microsoft.Extensions.ServiceDiscovery` | MS official, supports Consul / config-based |
| **Logging** | Serilog 4 | Structured, correlated with `TraceId` & `SpanId` |
| **API Docs** | Scalar 2.16 | Modern, beautiful alternative to Swagger UI |
| **Testing** | xUnit + Shouldly + NSubstitute | Behavior-driven assertions, fast execution |
| **Architecture Tests** | NetArchTest | Enforce layer dependency rules in CI |

---

## 📐 Architecture at a Glance

```
╔══════════════════════════════════════════════════════════════════════════════╗
║                    DDDJNet.AppHost  (Aspire 13 orchestration)                 ║
║          Declare services · resource topology · live Dashboard               ║
╚══════════════════════════════╤═══════════════════════════════════════════════╝
                               │ orchestrates
┌──────────────────────────────┴───────────────────────────────┐
│                  DDDJNet.ServiceDefaults                      │
│  OpenTelemetry · Health Checks · Service Discovery · HTTP     │
│  Resilience · Structured Logging  (Aspire-style one-liner)   │
└──────▲──────────────────────────────────────────▲─────────────┘
       │ reused by                               │ reused by
┌──────┴──────────────────┐              ┌──────┴──────────────┐
│     DDDJNet.Api         │              │   DDDJNet.Worker    │
│  Minimal API · Scalar   │              │  Outbox processor   │
│  Global exception       │              │  Background jobs     │
│  ProblemDetails         │              │                      │
└──────▲──────────────────┘              └──────▲───────────────┘
       │ Command/Query · DTO                     │ consume
┌──────┴──────────────────────────────────────────┴─────────────┐
│                  DDDJNet.Application                            │
│   MediatR · FluentValidation · Mapster · Pipeline Behaviors    │
│   (Validation → Logging → Performance → UnitOfWork)             │
└──────▲──────────────────────────────────────────▲─────────────┘
       │ Calls domain methods                    │ Repo interfaces
┌──────┴──────────────────────────────────────────┴─────────────┐
│                       DDDJNet.Domain                           │
│  Aggregates · Value Objects · Domain Events · Integration     │
│  Events · Specifications · Smart Enums · Repo interfaces      │
│  3 Bounded Contexts: Ordering · Inventory · Coupon            │
│  ⚠️  ZERO framework dependencies (pure C#)                    │
└──────────────────────▲────────────────────────────────────────┘
                       │ implements (DIP)
┌──────────────────────┴────────────────────────────────────────┐
│                    DDDJNet.Infrastructure                        │
│  EF Core 10 · Repositories · Interceptors · Outbox · Polly    │
│  ComplexProperty · JSON columns · Soft delete · Auditing       │
└──────────────────────────────────────────────────────────────┘
       ▲
       │ consumed by
┌──────┴────────────────────────────────────────────────────────┐
│                     DDDJNet.Shared  (Shared Kernel)             │
│   Result<T> · Error · Specification base · ISystemClock · IId │
│   Depends on nothing — usable by all layers                    │
└────────────────────────────────────────────────────────────────┘
```

> **Dependency rule (The Clean Architecture):** outer → inner. `Domain` has **zero framework
> dependencies**; `Shared` depends on nothing at all.

---

## 🧠 Bounded Context Demos

Every aggregate in DDDJNet is a **rich domain model** — business rules live in domain methods
that return `Result<T>`, hiding technical details from callers.

| Context | Aggregate | Key Business Rules | Events Raised |
|---------|-----------|--------------------|---------------|
| 🛒 **Ordering** | `Order` | State machine: `Draft → Pending → Paid → Shipped → Completed / Cancelled`; line items validated; total computed via domain method; **pessimistic stock reservation** | `OrderPlacedDomainEvent`, `OrderPaidDomainEvent`, `OrderShippedDomainEvent`, `OrderCancelledDomainEvent` |
| 📦 **Inventory** | `InventoryItem` | `OnHand` vs `Reserved` split; `Reserve → Ship → Release → Replenish`; low-stock notification when `OnHand < threshold`; concurrency-safe | `StockReservedDomainEvent`, `StockReleasedDomainEvent`, `StockShippedDomainEvent`, `LowStockDetectedDomainEvent` |
| 🎟️ **Coupon** | `Coupon` + `CouponClaim` | Lifecycle: `Draft → Active → (Paused / Expired / Depleted)`; per-user limit; min order amount; discount computed by Smart Enum `DiscountType`; anti-fraud freeze | `CouponActivatedDomainEvent`, `CouponClaimedDomainEvent`, `CouponUsedDomainEvent`, `CouponFrozenDomainEvent` |

Cross-context communication uses **Integration Events** delivered via the **Outbox Pattern** —
atomic with the aggregate's state change, retried on failure, and exactly-once at the message bus.

---

## 🏃 30-Second Quick Start

### Prerequisites

| Tool | Version | Required for |
|------|---------|--------------|
| [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) | `10.0.100+` | Building & running everything |
| [Docker Desktop](https://www.docker.com/) | 4.x | Local PostgreSQL 17 (one-liner) |
| [Aspire CLI](https://learn.microsoft.com/dotnet/aspire/cli/overview) | 13.x | Optional — for `aspire run` |

> 💡 Already have PostgreSQL locally? Skip Docker and just point the connection string at it.

### 1. Clone & restore

```bash
git clone https://github.com/dddjnet/DDDJNet.git
cd DDDJNet
dotnet restore
```

### 2. Start PostgreSQL 17

```bash
docker compose up -d      # spins up postgres:17-alpine
```

### 3. Run the API

```bash
cd src/DDDJNet.Api
dotnet run
```

### 4. Or run the whole stack with Aspire

```bash
aspire run                # opens the Aspire Dashboard automatically
```

Open in your browser:

- 🌐 **API root** → <http://localhost:5000>
- 📖 **Scalar interactive docs** → <http://localhost:5000/scalar>
- ❤️ **Health (live)** → <http://localhost:5000/health/live>
- 💚 **Health (ready)** → <http://localhost:5000/health/ready>
- 📊 **Prometheus metrics** → <http://localhost:5000/metrics>
- 🛰️ **Aspire Dashboard** → <http://localhost:15888> (only when using `aspire run`)

### 5. Try it end-to-end

```bash
# Create a customer
curl -X POST http://localhost:5000/api/v1/customers \
  -H "Content-Type: application/json" \
  -d '{"name":"Alice","email":"alice@example.com","province":"Beijing","city":"Beijing","street":"Chaoyang"}'

# Create a product
curl -X POST http://localhost:5000/api/v1/products \
  -H "Content-Type: application/json" \
  -d '{"name":"Mechanical Keyboard","sku":"KB-001","price":399,"currency":"CNY","initialStock":50}'

# Initialize inventory
curl -X POST http://localhost:5000/api/v1/inventory/items \
  -H "Content-Type: application/json" \
  -d '{"productId":"<your-product-id>","sku":"KB-001","initialOnHand":100,"warehouse":"WH01","lowStockThreshold":10}'

# Place an order
curl -X POST http://localhost:5000/api/v1/orders \
  -H "Content-Type: application/json" \
  -d '{"customerId":"<your-customer-id>","currency":"CNY","lines":[{"productId":"<your-product-id>","quantity":2}]}'

# Create a coupon
curl -X POST http://localhost:5000/api/v1/coupons \
  -H "Content-Type: application/json" \
  -d '{"name":"Welcome10","code":"WELCOME10","discountType":1,"discountValue":30,"minOrderAmount":100,"totalQuantity":100,"perUserLimit":1}'
```

🎉 That's it — you have a full DDD microservices stack running locally.

---

## 🛠️ Framework Capability Map

Every capability is **clickable** — the path leads to the canonical implementation. Read the file,
copy the pattern, ship the feature.

| Capability | What you can do | Entry point |
|------------|-----------------|-------------|
| 🧱 **Aggregate Root** | `class Order : AggregateRoot<OrderId>`, domain methods return `Result` | [`Domain/SeedWork/AggregateRoot.cs`](./src/DDDJNet.Domain/SeedWork/AggregateRoot.cs) |
| 💎 **Value Object** | Inherit `ValueObject`, implement `GetEqualityComponents` | [`Domain/SeedWork/ValueObject.cs`](./src/DDDJNet.Domain/SeedWork/ValueObject.cs) |
| 🆔 **Strongly-Typed Id** | `readonly record struct OrderId(Guid Value)` with `New()` / `From()` | [`Domain/SeedWork/Id.cs`](./src/DDDJNet.Domain/SeedWork/Id.cs) |
| 🎨 **Smart Enum** | `class OrderStatus : Enumeration<OrderStatus>`, can carry behavior | [`Domain/SeedWork/Enumeration.cs`](./src/DDDJNet.Domain/SeedWork/Enumeration.cs) |
| 📣 **Domain Event** | `RaiseDomainEvent(...)`, auto-dispatched after `SaveChanges` | [`Domain/SeedWork/DomainEvent.cs`](./src/DDDJNet.Domain/SeedWork/DomainEvent.cs) |
| 📡 **Integration Event** | Cross-service events → Outbox → async delivery | [`Domain/SeedWork/IntegrationEvent.cs`](./src/DDDJNet.Domain/SeedWork/IntegrationEvent.cs) |
| 📤 **Outbox Pattern** | Auto-capture integration events → `outbox_messages` table → background delivery | [`Infrastructure/Outbox/OutboxProcessor.cs`](./src/DDDJNet.Infrastructure/Outbox/OutboxProcessor.cs) |
| 🔍 **Specification Pattern** | Named, composable, reusable query criteria | [`Shared/Specifications/Specification.cs`](./src/DDDJNet.Shared/Specifications/Specification.cs) |
| ⚖️ **CQRS** | MediatR `ICommand` / `IQuery` + Handler + Pipeline Behaviors | [`Application/`](./src/DDDJNet.Application) |
| ✅ **Result Pattern** | `Result<T>` + `Error`, business failures explicit, no exceptions for control flow | [`Shared/Common/Result.cs`](./src/DDDJNet.Shared/Common/Result.cs) |
| 🛰️ **Observability** | OpenTelemetry Trace/Metrics + Prometheus endpoint | [`ServiceDefaults/Extensions.cs`](./src/DDDJNet.ServiceDefaults/Extensions.cs) |
| ❤️ **Health Checks** | `/health/live` + `/health/ready` + per-component checks | [`ServiceDefaults/Extensions.cs`](./src/DDDJNet.ServiceDefaults/Extensions.cs) |
| 🧭 **Service Discovery** | `Microsoft.Extensions.ServiceDiscovery` baked in | [`ServiceDefaults/Extensions.cs`](./src/DDDJNet.ServiceDefaults/Extensions.cs) |
| 🛡️ **Resilient HTTP** | `AddStandardResilienceHandler()` — retry + circuit-breaker + rate-limit + timeout | [`ServiceDefaults/Extensions.cs`](./src/DDDJNet.ServiceDefaults/Extensions.cs) |
| 🚀 **Aspire Orchestration** | AppHost project with declarative service topology | [`AppHost/Program.cs`](./src/DDDJNet.AppHost/Program.cs) |
| 🔒 **System.Threading.Lock** | Modern .NET 10 `Lock` type used throughout domain concurrency | [`Domain/SeedWork/AggregateRoot.cs`](./src/DDDJNet.Domain/SeedWork/AggregateRoot.cs) |
| 🆔 **UUIDv7 Ids** | Time-ordered, DB-friendly strongly-typed identifiers | [`Domain/SeedWork/Id.cs`](./src/DDDJNet.Domain/SeedWork/Id.cs) |
| ✨ **C# 14 `field` keyword** | Clean property accessors with backing field auto-generated | [`Domain/SeedWork/Entity.cs`](./src/DDDJNet.Domain/SeedWork/Entity.cs) |
| 🗂️ **EF Core 10 ComplexProperty** | Map value-object graphs without owned-type complexity | [`Infrastructure/Persistence/Configurations/`](./src/DDDJNet.Infrastructure/Persistence/Configurations) |
| 🧪 **Domain Unit Tests** | xUnit + Shouldly + NSubstitute, zero framework deps | [`tests/DDDJNet.Tests/Domain/`](./tests/DDDJNet.Tests/Domain) |

---

## 🧪 Run the Tests

```bash
# Run all tests
dotnet test

# Run with coverage
dotnet test --collect:"XPlat Code Coverage" --results-directory ./coverage

# Run only domain tests
dotnet test --filter "FullyQualifiedName~DDDJNet.Tests.Domain"

# Run a single test class
dotnet test --filter "FullyQualifiedName~OrderAggregateTests"
```

Current coverage — **80+ unit tests** across:

- 🛒 `OrderAggregateTests` — state machine, invariants, domain events
- 📦 `InventoryAggregateTests` — reserve / release / ship / replenish / low-stock
- 🎟️ `CouponAggregateTests` — discount calculation, activation, claim, freeze
- 💎 `ValueObjectTests` — equality, immutability
- 🔍 `SpecificationTests` — composition, translation to LINQ
- 🆔 `IdTests` — UUIDv7 generation, parsing, equality
- ✅ `ResultTests` — success / failure / error propagation

> 💡 **The test files are themselves a "how to use the framework" tutorial.** Read them first.

---

## 📂 Project Structure

```
DDDJNet/
├── src/
│   ├── DDDJNet.Domain/              # 🧠 Domain layer: zero-dependency pure C#
│   │   ├── Ordering/                 #    Aggregate, Value Objects, Events
│   │   ├── Inventory/
│   │   ├── Coupon/
│   │   └── SeedWork/                 #    AggregateRoot, Entity, ValueObject, Id, EventBase
│   │
│   ├── DDDJNet.Application/         # 🎯 Application layer: MediatR + validation + mapping
│   │   ├── Ordering/Commands/        #    CreateOrder, PayOrder, ShipOrder
│   │   ├── Ordering/Queries/         #    GetOrderById, ListOrders
│   │   ├── Behaviors/                #    Validation, Logging, Performance, UoW
│   │   └── Abstractions/             #    IUnitOfWork, ICurrentUser, ISystemClock
│   │
│   ├── DDDJNet.Infrastructure/      # 🔧 Infrastructure: EF Core + interceptors + Outbox
│   │   ├── Persistence/              #    DbContext, Configurations, Repositories
│   │   ├── Outbox/                   #    OutboxProcessor, OutboxMessage
│   │   ├── Interceptors/             #    SoftDelete, Auditing, DomainEventDispatcher
│   │   └── DependencyInjection.cs
│   │
│   ├── DDDJNet.Api/                 # 🌐 Presentation: Minimal API + middleware
│   │   ├── Endpoints/                #    One file per aggregate
│   │   ├── Middleware/               #    ExceptionHandler, TraceIdEnricher
│   │   └── Program.cs
│   │
│   ├── DDDJNet.ServiceDefaults/     # 🛰️ Cross-cutting (Aspire-style)
│   │   └── Extensions.cs             #    AddServiceDefaults() — one line, full setup
│   │
│   ├── DDDJNet.AppHost/             # 🚀 Aspire orchestration
│   │   └── Program.cs                #    Declarative service topology
│   │
│   ├── DDDJNet.Worker/              # 👷 Background services (Outbox processor)
│   │
│   └── DDDJNet.Shared/              # 🤝 Shared kernel
│       ├── Common/                   #    Result, Error, ErrorType
│       ├── Specifications/           #    Specification<T> base
│       └── Time/                     #    ISystemClock, SystemClock
│
├── tests/
│   ├── DDDJNet.Tests/               # 🧪 80+ unit tests (Domain + Application)
│   ├── DDDJNet.ArchitectureTests/   # 🏛️ NetArchTest layer-rule enforcement
│   └── DDDJNet.IntegrationTests/    # 🔌 Testcontainers-based E2E
│
├── docs/                            # 📚 Full documentation (see below)
├── samples/                         # 🎓 End-to-end sample apps
├── docker-compose.yml               # 🐳 PostgreSQL 17 + Redis + Seq + Prometheus
├── DDDJNet.slnx
├── Directory.Packages.props          # 📦 Centralized package management
├── Directory.Build.props            # ⚙️ Common MSBuild properties
├── global.json                      # 🎯 Pin .NET 10 SDK
├── .editorconfig                    # ✏️ Consistent style
├── .github/                         # 🔁 CI workflows, issue templates
├── LICENSE                          # ⚖️ MIT
├── CONTRIBUTING.md
├── CHANGELOG.md
└── README.md / README.en.md
```

---

## 📚 Documentation

Full documentation lives in [`docs/`](./docs/INDEX.md). Pick your path:

| Document | For whom | What's inside |
|----------|----------|---------------|
| 📖 [INDEX](./docs/INDEX.md) | Everyone | Master index of all docs |
| 🚀 [GETTING-STARTED.md](./docs/GETTING-STARTED.md) | First-time users | Zero-to-running in 10 minutes |
| 🏛️ [ARCHITECTURE.md](./docs/ARCHITECTURE.md) | Architects / senior devs | Layered responsibilities, dependency rules, DDD building blocks |
| 📐 [ARCHITECTURE-C4.md](./docs/ARCHITECTURE-C4.md) | Architects | C4 model diagrams (Context / Container / Component / Code) |
| 🎓 [TUTORIAL.md](./docs/TUTORIAL.md) | Learners | Build an aggregate end-to-end |
| 🤖 [TUTORIAL-MCP.md](./docs/TUTORIAL-MCP.md) | AI explorers | Wire DDDJNet into Claude / Cursor in 5 min |
| 🧩 [PATTERNS.md](./docs/PATTERNS.md) | Practitioners | Aggregate, Spec, Outbox, Saga, Anti-Corruption Layer |
| ✅ [BEST-PRACTICES.md](./docs/BEST-PRACTICES.md) | All devs | DDD coding conventions, naming, common pitfalls |
| 💾 [CACHING.md](./docs/CACHING.md) | Backend | HybridCache, stampede protection, tag invalidation |
| ⚡ [OUTPUT-CACHE.md](./docs/OUTPUT-CACHE.md) | Backend | .NET 8+ response caching with tag invalidation |
| 🛡️ [EXCEPTION-HANDLING.md](./docs/EXCEPTION-HANDLING.md) | Backend | RFC 7807 ProblemDetails |
| 🚦 [RATE-LIMITING.md](./docs/RATE-LIMITING.md) | Backend | Token bucket / sliding window / distributed limiting |
| 🆔 [STRONG-TYPED-ID.md](./docs/STRONG-TYPED-ID.md) | Devs | UUIDv7, compile-time safety |
| ❓ [MAYBE-PATTERN.md](./docs/MAYBE-PATTERN.md) | Devs | Maybe monad, Map / Bind chaining |
| 📬 [OUTBOX.md](./docs/OUTBOX.md) | Microservices | Distributed events, Inbox idempotency, DLQ |
| 🏢 [MULTI-TENANCY.md](./docs/MULTI-TENANCY.md) | SaaS | Three isolation strategies |
| 🧪 [TESTING.md](./docs/TESTING.md) | Devs | Unit / integration / architecture / E2E |
| 📡 [OBSERVABILITY.md](./docs/OBSERVABILITY.md) | SREs | OTel + Grafana + business metrics |
| ⚡ [PERFORMANCE.md](./docs/PERFORMANCE.md) | Architects | 8 optimization categories + AOT-friendly code |
| 🛡️ [SECURITY.md](./docs/SECURITY.md) | Security | OAuth2.1 / JWT / mTLS / OWASP |
| 🌐 [MICROSERVICES.md](./docs/MICROSERVICES.md) | Platform engineers | Aspire, YARP, service discovery, resilience, Saga |
| 📜 [MIGRATION-GUIDE.md](./docs/MIGRATION-GUIDE.md) | Migrators | From ABP / Furion / eShop |
| ⚖️ [COMPARISON.md](./docs/COMPARISON.md) | Evaluators | DDDJNet vs ABP / Furion / CleanArch / eShopOnAspire |
| 🗺️ [ROADMAP.md](./docs/ROADMAP.md) | Contributors | v1.0 → v3.0 milestones and features |
| ❓ [FAQ.md](./docs/FAQ.md) | Curious | "Why yet another framework?" — answered |
| 📣 [PROMOTION.md](./docs/PROMOTION.md) | Evangelists | How to grow the DDDJNet community |
| 📈 [STAR-GROWTH-PLAYBOOK.md](./docs/STAR-GROWTH-PLAYBOOK.md) | Maintainers | 12-week 0→5K Star playbook |
| 🤝 [COMMUNITY.md](./docs/COMMUNITY.md) | Everyone | Code of conduct, channels, governance |
| 📜 [CHANGELOG.md](./CHANGELOG.md) | Upgraders | Version history and migration notes |
| 🔒 [SECURITY.md](./SECURITY.md) | Security researchers | Vulnerability disclosure policy |
| 🤖 [MCP.md](./docs/MCP.md) | AI explorers | Model Context Protocol integration |
| 🎨 [BRANDING.md](./docs/BRANDING.md) | Contributors | Logo / colors / visual identity |
| 💰 [SPONSOR.md](./docs/SPONSOR.md) | Sponsors | GitHub Sponsor & enterprise tiers |

### 📊 Deep Research (10 reports, 95k words)

| Report | Words | Value |
|--------|-------|-------|
| 🆚 [2026 Framework Competitive Research](./docs/2026-DDDJNet-Framework-Competitive-Research.md) | 11k | DDDJNet vs 10 frameworks + 25 improvement actions |
| 🔬 [.NET 10 + Aspire 13 Best Practices](./docs/2026-NET10-Aspire-Best-Practices-Research.md) | 14k | LINQ 361× speedup / HybridCache / AOT |
| 🌐 [Microservices / Distributed Systems 2026](./docs/2026-Microservices-Distributed-Systems-Research.md) | 18k | Wolverine 70× / Saga / OTel / NativeAOT |
| 🚀 [GitHub Star Growth Playbook](./docs/2026-GitHub-Star-Growth-Research.md) | 14k | 12 case studies / 20 KOLs / Show HN templates |
| [DDDJNet-Best-Practices-Research-2026](./docs/DDDJNet-Best-Practices-Research-2026.md) | 15k | 10 frameworks + 3-phase roadmap |
| [DDD-Best-Practices-and-Patterns-Report](./docs/DDD-Best-Practices-and-Patterns-Report.md) | 16k | DDD tactical patterns deep-dive |
| [DDDJNet-Popular-Frameworks-Research-2026](./docs/DDDJNet-Popular-Frameworks-Research-2026.md) | 7k | 8 frameworks + 18 actions |
| [DDDJNet-Framework-Research-Report](./docs/DDDJNet-Framework-Research-Report.md) | 9.6k | Self-capability assessment |

---

## 🤝 Contributing & Community

**DDDJNet is community-driven.** We welcome all forms of contribution:

- 🐛 **File an issue** → [Issue templates](./.github/ISSUE_TEMPLATE/)
- 🔧 **Send a PR** → read [CONTRIBUTING.md](./CONTRIBUTING.md) first
- 📖 **Improve docs** → typos, examples, translations all count
- 🎥 **Make a video tutorial** → Bilibili / YouTube / your blog
- 💬 **Answer questions** → help someone in Discussions
- 🌍 **Translate** → English ⇄ 中文 ⇄ Español ⇄ 日本語

### Community channels

| Channel | Use it for |
|---------|-----------|
| 💬 [GitHub Discussions](https://github.com/dddjnet/DDDJNet/discussions) | Ideas, Q&A, Show & Tell |
| 🐛 [GitHub Issues](https://github.com/dddjnet/DDDJNet/issues) | Bug reports, feature requests |
| 💜 [Discord](https://discord.gg/dddjnet) | Real-time chat, office hours |
| 🐦 [X / Twitter](https://x.com/dddjnet) | News, releases, tips |
| 📺 [YouTube](https://youtube.com/@dddjnet) | Deep-dive video tutorials |
| 📝 [Blog](https://dddjnet.dev/blog) | Engineering posts, case studies |

### Code of conduct

We follow the [Contributor Covenant](./docs/COMMUNITY.md#code-of-conduct). Be kind, be patient,
teach and learn. 🤝

---

## 💖 Sponsors

DDDJNet is **free, open-source, and community-funded**. None of this would be possible without the
generosity of our sponsors.

### 🥇 Gold sponsors

<!-- Gold sponsor logos (200×60) will appear here -->
<a href="#sponsor"><img src="https://placehold.co/200x60/512BD4/FFFFFF?text=Your+Logo+Here" alt="Your logo" /></a>

### 🥈 Silver sponsors

<!-- Silver sponsor logos (120×40) will appear here -->
<a href="#sponsor"><img src="https://placehold.co/120x40/239120/FFFFFF?text=Your+Logo" alt="Your logo" /></a>
<a href="#sponsor"><img src="https://placehold.co/120x40/239120/FFFFFF?text=Your+Logo" alt="Your logo" /></a>

### 🥉 Backers

<!-- Backer names will appear here -->
[Become a sponsor](https://github.com/sponsors/dddjnet) — your logo here, your money fueling
the roadmap. 🫶

> 🏢 **Your company uses DDDJNet?** [Tell us](mailto:hello@dddjnet.dev) and we'll feature you
> in the case-studies section.

---

## ⭐ Star History

If DDDJNet has saved you time, **a ⭐ is the cheapest way to say thanks** — and it helps
others discover the project.

<a href="https://star-history.com/#dddjnet/DDDJNet&Date">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="https://api.star-history.com/svg?repos=dddjnet/DDDJNet&type=Date&theme=dark" />
    <source media="(prefers-color-scheme: light)" srcset="https://api.star-history.com/svg?repos=dddjnet/DDDJNet&type=Date" />
    <img alt="Star History Chart" src="https://api.star-history.com/svg?repos=dddjnet/DDDJNet&type=Date" />
  </picture>
</a>

👉 **[View on star-history.com](https://star-history.com/#dddjnet/DDDJNet&Date)**

---

## 📄 License

DDDJNet is released under the **[MIT License](./LICENSE)**. Free for commercial use, no
strings attached, no telemetry, no surprise licensing fees.

```
MIT License

Copyright (c) 2025-2026 DDDJNet Contributors

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.
```

---

## 💌 Final Word

<div align="center">

### 🌟 If DDDJNet helps you, here's how you can give back:

**⭐ Star this repo** — it costs nothing, means everything
**📢 Tweet about it** — your one post might save someone from anemic-model hell
**💬 Join the Discord** — share what you're building
**🔧 Send a PR** — even a typo fix counts

<br/>

**Made with ☕ and 💜 by the DDDJNet Contributors**

*Empowering developers to write code that speaks the language of the business.*

<br/>

[🚀 Get Started](./docs/GETTING-STARTED.md) · [⭐ Star](#-star-history) · [💜 Join Discord](https://discord.gg/dddjnet) · [📚 Read the Docs](./docs/INDEX.md)

</div>
