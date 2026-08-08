using DDDJNet.Api.Common;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace DDDJNet.Api.Endpoints;

/// <summary>
/// Order Bounded Context 的端点模块 —— 实现 <see cref="IEndpointModule"/>。
/// <para>注意:此模块尚未迁移到 Module 风格(沿用原 <c>MapOrderEndpoints</c>),
/// 留作下一阶段演示 <c>ICarterModule</c> 风格的迁移模板。</para>
/// </summary>
public sealed class OrderEndpointModule : IEndpointModule
{
    public string Tag => "Orders";
    public string? RoutePrefix => "/api/v{version:apiVersion}/orders";

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints
            .MapGroup(this.RoutePrefix!)
            .WithTags(this.Tag)
            .WithOpenApi();

        // 委派给静态方法,保持与原 MapOrderEndpoints 兼容
        OrderEndpoints.MapOrderEndpoints(group);
    }
}
