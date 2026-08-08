# syntax=docker/dockerfile:1.7
# ─────────────────────────────────────────────────────────────
# DDDJNet API — Multi-stage Docker build for .NET 10
# Target image: ~120 MB, startup < 500 ms
# ─────────────────────────────────────────────────────────────

ARG DOTNET_VERSION=10.0

# ── 1. Build stage ──
FROM mcr.microsoft.com/dotnet/sdk:${DOTNET_VERSION} AS build
WORKDIR /src

# Copy NuGet cache separately for better layer caching
COPY nuget.config Directory.Build.props ./
COPY src/DDDJNet.Shared/DDDJNet.Shared.csproj          src/DDDJNet.Shared/
COPY src/DDDJNet.Domain/DDDJNet.Domain.csproj          src/DDDJNet.Domain/
COPY src/DDDJNet.Application/DDDJNet.Application.csproj src/DDDJNet.Application/
COPY src/DDDJNet.Infrastructure/DDDJNet.Infrastructure.csproj src/DDDJNet.Infrastructure/
COPY src/DDDJNet.ServiceDefaults/DDDJNet.ServiceDefaults.csproj src/DDDJNet.ServiceDefaults/
COPY src/DDDJNet.Api/DDDJNet.Api.csproj                src/DDDJNet.Api/

RUN --mount=type=cache,target=/root/.nuget/packages \
    dotnet restore src/DDDJNet.Api/DDDJNet.Api.csproj

# Now copy the rest
COPY . .

RUN --mount=type=cache,target=/root/.nuget/packages \
    dotnet publish src/DDDJNet.Api/DDDJNet.Api.csproj \
        -c Release \
        -o /app/publish \
        --no-restore \
        /p:UseAppHost=true \
        /p:EnableCompressionInSingleFile=true

# ── 2. Runtime stage (Alpine for small footprint) ──
FROM mcr.microsoft.com/dotnet/aspnet:${DOTNET_VERSION}-alpine AS runtime
WORKDIR /app

# Install ICU for globalization (date/time/currency formatting)
RUN apk add --no-cache icu-libs

# Create a non-root user
RUN addgroup -S dddjnet && adduser -S dddjnet -G dddjnet
USER dddjnet

COPY --from=build --chown=dddjnet:dddjnet /app/publish .

ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false \
    DOTNET_RUNNING_IN_CONTAINER=true \
    DOTNET_NOLOGO=true \
    DOTNET_CLI_TELEMETRY_OPTOUT=true

EXPOSE 8080

HEALTHCHECK --interval=30s --timeout=5s --start-period=10s --retries=3 \
    CMD wget --no-verbose --tries=1 --spider http://localhost:8080/health/live || exit 1

ENTRYPOINT ["dotnet", "DDDJNet.Api.dll"]
