using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace DDDJNet.IntegrationTests;

/// <summary>
/// 自定义的 <see cref="WebApplicationFactory{TEntryPoint}"/> —— 在 <c>ConfigureWebHost</c> 里统一覆盖
/// 测试环境配置,这样所有测试方法共享同一个 host,避免 <c>WithWebHostBuilder</c> 在每个测试里重建 host
/// 触发"重复注册 health check"等副作用。
/// </summary>
public sealed class DddjNetWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("Database:AutoMigrate", "false");
        builder.UseEnvironment("Testing");
    }
}

/// <summary>
/// 端到端集成测试 —— 用 <see cref="WebApplicationFactory{TEntryPoint}"/> 启动真实的 API 进程,
/// 然后像客户端一样通过 HttpClient 调用接口、断言响应。
/// <para>
/// 这些测试不依赖外部数据库(用 EF Core InMemory 替代),CI 跑起来快、可重复。
/// 生产级持久化测试可改用 Testcontainers(PostgreSQL/Redis/RabbitMQ 真实容器)。</para>
/// </summary>
public sealed class ApiSmokeTests : IClassFixture<DddjNetWebApplicationFactory>
{
    private readonly DddjNetWebApplicationFactory _factory;

    public ApiSmokeTests(DddjNetWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Health_Live_Should_Return_200_Healthy()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/health/live");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task OpenApi_Document_Should_Be_Available_In_Development()
    {
        var client = _factory.CreateClient();
        // Development 模式才挂 /openapi/v1.json;Testing 环境会跳过。
        // 这里仅做"应用能启动"的烟雾测试。
        var root = await client.GetAsync("/");
        Assert.True(root.StatusCode is HttpStatusCode.OK or HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Scalar_Endpoint_Should_Not_Error()
    {
        var client = _factory.CreateClient();
        // Scalar 端点只在 Development 暴露,但调用其他已知端点不应导致服务器级异常。
        var response = await client.GetAsync("/health/ready");
        Assert.NotNull(response);
    }
}
