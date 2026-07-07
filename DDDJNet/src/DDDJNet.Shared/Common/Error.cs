namespace DDDJNet.Shared.Common;

/// <summary>
/// 统一错误模型 —— 框架里所有"出错"的描述都走这里。
/// <para>
/// 为什么不用 Exception？因为异常是用来处理"意外"的，而像"邮箱格式不对"、"余额不足"这类
/// 业务上的"预期失败"，用 <see cref="Error"/> 显式表达更清晰、更可追溯，也更好测试。
/// </para>
/// <para>设计灵感来自 Rust 的 Result、Go 的 (value, err) 以及 Functional DDD 思想。</para>
/// </summary>
/// <param name="Code">错误码，方便前端/日志做映射，例如 "order.insufficient_stock"</param>
/// <param name="Description">人类可读的错误描述</param>
/// <param name="Type">错误分类，默认 <see cref="ErrorType.Failure"/></param>
public sealed record Error(
    string Code,
    string Description,
    ErrorType Type = ErrorType.Failure)
{
    /// <summary>无错误（用于 Result 成功时的占位）。永远不要直接使用它返回失败哦。</summary>
    public static readonly Error None = new(string.Empty, string.Empty, ErrorType.None);

    /// <summary>快速构造一个"业务冲突"类错误，例如状态机非法跳转。</summary>
    public static Error Conflict(string code, string description) =>
        new(code, description, ErrorType.Conflict);

    /// <summary>快速构造一个"未找到"类错误，例如查不到对应的聚合根。</summary>
    public static Error NotFound(string code, string description) =>
        new(code, description, ErrorType.NotFound);

    /// <summary>快速构造一个"校验不通过"类错误，例如入参不合法。</summary>
    public static Error Validation(string code, string description) =>
        new(code, description, ErrorType.Validation);

    /// <summary>快速构造一个"未授权"类错误。</summary>
    public static Error Unauthorized(string code, string description) =>
        new(code, description, ErrorType.Unauthorized);

    public override string ToString() => $"[{Code}] {Description}";
}

/// <summary>
/// 错误分类枚举。最终在 API 层会据此映射到对应的 HTTP 状态码，
/// 这样一条错误就能"自解释"该返回 404 还是 409 还是 400。
/// </summary>
public enum ErrorType
{
    /// <summary>无错误。</summary>
    None = 0,

    /// <summary>通用失败，对应 400 / 500。</summary>
    Failure = 1,

    /// <summary>校验失败，对应 400。</summary>
    Validation = 2,

    /// <summary>未找到，对应 404。</summary>
    NotFound = 3,

    /// <summary>冲突（状态/并发），对应 409。</summary>
    Conflict = 4,

    /// <summary>未授权，对应 401。</summary>
    Unauthorized = 5,

    /// <summary>禁止访问，对应 403。</summary>
    Forbidden = 6,
}
