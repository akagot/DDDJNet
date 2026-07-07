namespace CleanArch.Ddd.Domain.SeedWork;

/// <summary>
/// 软删除标记。基础设施层会自动过滤被软删除的实体。
/// </summary>
public interface ISoftDeletable
{
    bool IsDeleted { get; set; }

    DateTimeOffset? DeletedAt { get; set; }
}

/// <summary>
/// 审计标记。基础设施层通过拦截器在 SaveChanges 时自动填充。
/// </summary>
public interface IAuditable
{
    DateTimeOffset CreatedAt { get; set; }

    string? CreatedBy { get; set; }

    DateTimeOffset? UpdatedAt { get; set; }

    string? UpdatedBy { get; set; }
}

/// <summary>
/// 并发令牌。防止丢失更新。
/// </summary>
public interface IHasConcurrencyStamp
{
    string ConcurrencyStamp { get; set; }
}
