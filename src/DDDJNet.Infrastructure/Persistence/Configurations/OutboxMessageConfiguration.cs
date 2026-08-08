using DDDJNet.Domain.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DDDJNet.Infrastructure.Persistence.Configurations;

/// <summary>
/// Outbox 消息实体映射。演示 EF Core 10 的"复杂属性 / 值转换器"实战。
/// </summary>
internal sealed class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure(EntityTypeBuilder<OutboxMessage> builder)
    {
        builder.ToTable("outbox_messages");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.EventType).HasColumnName("event_type").HasMaxLength(500).IsRequired();
        builder.Property(x => x.Payload).HasColumnName("payload").HasColumnType("jsonb").IsRequired();
        builder.Property(x => x.OccurredOn).HasColumnName("occurred_on");
        builder.Property(x => x.CreatedOn).HasColumnName("created_on");
        builder.Property(x => x.ProcessedOn).HasColumnName("processed_on");
        builder.Property(x => x.Error).HasColumnName("error").HasMaxLength(2000);
        builder.Property(x => x.RetryCount).HasColumnName("retry_count");
        builder.Property(x => x.NextRetryOn).HasColumnName("next_retry_on");

        // 后台轮询：未处理 + 到达重试时间的优先取出。
        builder.HasIndex(x => new { x.ProcessedOn, x.NextRetryOn })
            .HasDatabaseName("ix_outbox_messages_pending");
    }
}
