namespace CleanArch.Ddd.Application.Common;

/// <summary>
/// 统一返回结果。在命令/查询处理完成后封装为标准结构，便于 Web 层统一序列化。
/// </summary>
public class Result
{
    public bool Success { get; init; }

    public string? Message { get; init; }

    public string? Code { get; init; }

    public object? Data { get; init; }

    public static Result Ok(object? data = null, string? message = null) =>
        new() { Success = true, Data = data, Message = message };

    public static Result Fail(string message, string code = "FAILURE", object? data = null) =>
        new() { Success = false, Message = message, Code = code, Data = data };
}

/// <summary>
/// 泛型结果，便于携带强类型数据。
/// </summary>
public sealed class Result<T> : Result
{
    public new T? Data { get; init; }

    public static Result<T> Ok(T data, string? message = null) =>
        new() { Success = true, Data = data, Message = message };

    public static Result<T> Fail(string message, string code = "FAILURE") =>
        new() { Success = false, Message = message, Code = code };
}

/// <summary>
/// 分页结果。
/// </summary>
public sealed class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; init; } = [];

    public int Total { get; init; }

    public int Page { get; init; }

    public int PageSize { get; init; }

    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(Total / (double)PageSize);

    public static PagedResult<T> Create(IReadOnlyList<T> items, int total, int page, int pageSize) =>
        new() { Items = items, Total = total, Page = page, PageSize = pageSize };
}
