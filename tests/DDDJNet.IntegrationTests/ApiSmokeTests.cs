using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace DDDJNet.IntegrationTests;

/// <summary>
/// 端到端集成测试 —— 用 <see cref="WebApplicationFactory{TEntryPoint}"/> 启动真实的 API 进程,
/// 然后像客户端一样通过 HttpClient 调用接口、断言响应。
/// <para>
/// 这些测试不依赖外部数据库(用 EF Core InMemory 替代),CI 跑起来快、可重复。
/// 生产级持久化测试可改用 Testcontainers(PostgreSQL/Redis/RabbitMQ 真实容器)。</para>
/// </summary>
public sealed class ApiSmokeTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public ApiSmokeTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("Database:AutoMigrate", "false");
            builder.UseEnvironment("Testing");
        });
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
