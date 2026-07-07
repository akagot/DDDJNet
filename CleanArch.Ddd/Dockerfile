# 构建阶段
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# 先拷贝中央包管理与项目文件，最大化 Docker 缓存命中
COPY Directory.Build.props Directory.Packages.props ./
COPY src/CleanArch.Ddd.Domain/CleanArch.Ddd.Domain.csproj src/CleanArch.Ddd.Domain/
COPY src/CleanArch.Ddd.Application/CleanArch.Ddd.Application.csproj src/CleanArch.Ddd.Application/
COPY src/CleanArch.Ddd.Infrastructure/CleanArch.Ddd.Infrastructure.csproj src/CleanArch.Ddd.Infrastructure/
COPY src/CleanArch.Ddd.Migrations/CleanArch.Ddd.Migrations.csproj src/CleanArch.Ddd.Migrations/
COPY src/CleanArch.Ddd.Web.Api/CleanArch.Ddd.Web.Api.csproj src/CleanArch.Ddd.Web.Api/
COPY CleanArch.Ddd.sln ./

RUN dotnet restore

# 拷贝源码并构建
COPY src/ ./src/
RUN dotnet publish src/CleanArch.Ddd.Web.Api/CleanArch.Ddd.Web.Api.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

# 运行阶段
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080

COPY --from=build /app/publish ./
ENTRYPOINT ["dotnet", "CleanArch.Ddd.Web.Api.dll"]
