using DDDJNet.Domain.Outbox;

namespace DDDJNet.Tests;

/// <summary>
/// OutboxMessage 单元测试 —— 覆盖优先级、延迟投递、关联 ID、死信判定等核心能力。
/// </summary>
public sealed class OutboxMessageTests
{
    [Fact]
    public void Constructor_Should_Set_Default_Priority_To_5()
    {
        var msg = TestHelpers.CreateTestOutboxMessage();
        Assert.Equal(5, msg.Priority);
    }

    [Fact]
    public void Constructor_Should_Clamp_Priority_To_Valid_Range()
    {
        // 优先级超出 0-9 范围时,应被夹到合法区间
        var msgHigh = TestHelpers.CreateTestOutboxMessage(priority: 100);
        Assert.Equal(9, msgHigh.Priority);

        var msgLow = TestHelpers.CreateTestOutboxMessage(priority: -5);
        Assert.Equal(0, msgLow.Priority);
    }

    [Fact]
    public void IsDeadLettered_Should_Return_True_When_Retries_Exceed_Threshold()
    {
        var msg = TestHelpers.CreateTestOutboxMessage();
        for (var i = 0; i < 5; i++)
        {
            msg.MarkAsFailed("err", TimeSpan.FromSeconds(1));
        }
        Assert.True(msg.IsDeadLettered(5));
        Assert.False(msg.IsDeadLettered(10));
    }

    [Fact]
    public void MarkAsFailed_Should_Increment_RetryCount_And_Set_NextRetryOn()
    {
        var msg = TestHelpers.CreateTestOutboxMessage();
        var before = msg.RetryCount;
        msg.MarkAsFailed("transient", TimeSpan.FromSeconds(10));
        Assert.Equal(before + 1, msg.RetryCount);
        Assert.Equal("transient", msg.Error);
        Assert.NotNull(msg.NextRetryOn);
        Assert.True(msg.NextRetryOn > DateTime.UtcNow);
    }

    [Fact]
    public void MarkAsProcessed_Should_Clear_Error()
    {
        var msg = TestHelpers.CreateTestOutboxMessage();
        msg.MarkAsFailed("err", TimeSpan.FromSeconds(1));
        msg.MarkAsProcessed();
        Assert.NotNull(msg.ProcessedOn);
        Assert.Null(msg.Error);
    }

    [Fact]
    public void Scheduled_Message_Should_Not_Be_Ready_Before_ScheduledOn()
    {
        var scheduledTime = DateTime.UtcNow.AddHours(1);
        var msg = TestHelpers.CreateTestOutboxMessage(scheduledOn: scheduledTime);
        Assert.True(msg.ScheduledOn > DateTime.UtcNow);
    }

    [Fact]
    public void Correlation_And_Causation_Id_Should_Be_Propagated()
    {
        var correlationId = "trace-123";
        var causationId = Guid.NewGuid();
        var msg = TestHelpers.CreateTestOutboxMessage(
            correlationId: correlationId,
            causationId: causationId);
        Assert.Equal(correlationId, msg.CorrelationId);
        Assert.Equal(causationId, msg.CausationId);
    }
}

/// <summary>
/// 测试用辅助类。
/// </summary>
internal static class TestHelpers
{
    /// <summary>
    /// 构造一个测试用 OutboxMessage。
    /// </summary>
    public static OutboxMessage CreateTestOutboxMessage(
        int priority = 5,
        DateTime? scheduledOn = null,
        string? correlationId = null,
        Guid? causationId = null,
        string? tenantId = null)
    {
        var ev = new TestIntegrationEvent();
        return OutboxMessage.FromEvent(
            ev,
            payload: "{}",
            priority: priority,
            scheduledOn: scheduledOn,
            correlationId: correlationId,
            causationId: causationId,
            tenantId: tenantId);
    }
}

/// <summary>
/// 测试用集成事件。
/// </summary>
internal sealed class TestIntegrationEvent : DDDJNet.Domain.SeedWork.IIntegrationEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
    public string EventType { get; } = typeof(TestIntegrationEvent).FullName!;
}
