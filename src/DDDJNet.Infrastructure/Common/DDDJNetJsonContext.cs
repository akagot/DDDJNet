using System.Text.Json;
using System.Text.Json.Serialization;
using DDDJNet.Domain.Coupons;
using DDDJNet.Domain.Inventory.Items;
using DDDJNet.Domain.Ordering.Orders;
using DDDJNet.Domain.Outbox;
using DDDJNet.Domain.SeedWork;

namespace DDDJNet.Shared.Serialization;

/// <summary>
/// 框架级 System.Text.Json 源生成器上下文(为 Native AOT 和 Trimming 优化准备)。
/// <para>
/// 任何需要序列化/反序列化的类型(尤其是事件、DTO、Outbox 消息)都应在此登记,
/// 避免运行时的反射调用,从而获得更小的体积、更快的冷启动、更稳的可裁剪性。</para>
/// <para>
/// 灵感来自 .NET 8+ 推荐的 <c>JsonSerializerContext</c> 模式。</para>
/// </summary>
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    WriteIndented = false,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    UseStringEnumConverter = true,
    Converters = [typeof(UuidV7JsonConverter)])]
[JsonSerializable(typeof(OutboxMessage))]
[JsonSerializable(typeof(OrderPlacedIntegrationEvent))]
[JsonSerializable(typeof(OrderPlacedLine))]
[JsonSerializable(typeof(OrderStatusChangedIntegrationEvent))]
[JsonSerializable(typeof(InventoryAdjustedIntegrationEvent))]
[JsonSerializable(typeof(CouponClaimedIntegrationEvent))]
[JsonSerializable(typeof(IIntegrationEvent), TypeInfoPropertyName = "IIntegrationEvent")]
[JsonSerializable(typeof(IDomainEvent), TypeInfoPropertyName = "IDomainEvent")]
public sealed partial class DDDJNetJsonContext : JsonSerializerContext
{
}

/// <summary>
/// UUID v7 的 JsonConverter —— 直接以 <c>string</c> 输出,避免 .NET 默认的 "Guid" 格式被误读。
/// </summary>
public sealed class UuidV7JsonConverter : JsonConverter<Guid>
{
    public override Guid Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        reader.TokenType == JsonTokenType.String
            ? Guid.Parse(reader.GetString()!)
            : reader.GetGuid();

    public override void Write(Utf8JsonWriter writer, Guid value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.ToString());
}
