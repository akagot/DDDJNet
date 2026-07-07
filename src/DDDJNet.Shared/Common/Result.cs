namespace DDDJNet.Shared.Common;

/// <summary>
/// Result 模式的非泛型版本，表示一个"只有成败、没有返回值"的操作结果。
/// 搭配 <see cref="Result{T}"/> 一起使用，构成框架统一的错误处理风格。
/// </summary>
public readonly record struct Result
{
    /// <summary>是否成功。</summary>
    public bool IsSuccess { get; }

    /// <summary>是否失败。</summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>失败时携带的错误信息；成功时为 <see cref="Error.None"/>。</summary>
    public Error Error { get; }

    private Result(bool isSuccess, Error error)
    {
        // 防御性校验：成功就不能带错误，失败就必须带错误。
        if (isSuccess && error != Error.None)
            throw new InvalidOperationException("成功的结果不能携带错误信息。");
        if (!isSuccess && error == Error.None)
            throw new InvalidOperationException("失败的结果必须提供错误信息。");

        IsSuccess = isSuccess;
        Error = error;
    }

    /// <summary>构造一个成功结果。</summary>
    public static Result Success() => new(true, Error.None);

    /// <summary>构造一个失败结果。</summary>
    public static Result Failure(Error error) => new(false, error);

    /// <summary>允许隐式从 <see cref="Error"/> 构造失败的 <see cref="Result"/>，写起来更省事。</summary>
    public static implicit operator Result(Error error) => Failure(error);

    /// <summary>从一个有值的 <see cref="Result{T}"/> 转成无值 <see cref="Result"/>。</summary>
    public static Result<T> Success<T>(T value) => Result<T>.Success(value);

    /// <summary>
    /// 模式匹配：成功走 onSuccess，失败走 onFailure。链式处理时很顺手。
    /// </summary>
    public TResult Match<TResult>(
        Func<TResult> onSuccess,
        Func<Error, TResult> onFailure) =>
        IsSuccess ? onSuccess() : onFailure(Error);
}

/// <summary>
/// Result 模式的泛型版本，表示一个"可能成功带值、也可能失败带错误"的操作结果。
/// <para>
/// 这是整个 DDDJNet 应用层与领域层之间传递数据的核心载体：
/// 领域方法返回 <see cref="Result{T}"/> 表达业务结论，应用层据此决定如何响应。
/// </para>
/// </summary>
/// <typeparam name="T">成功时携带的值类型。</typeparam>
public readonly record struct Result<T>
{
    /// <summary>是否成功。</summary>
    public bool IsSuccess { get; }

    /// <summary>是否失败。</summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>失败时携带的错误信息。</summary>
    public Error Error { get; }

    /// <summary>成功时携带的值；失败时访问会抛异常，请先判断 <see cref="IsSuccess"/>。</summary>
    public T Value { get; }

    private Result(bool isSuccess, T value, Error error)
    {
        if (isSuccess && error != Error.None)
            throw new InvalidOperationException("成功的结果不能携带错误信息。");
        if (!isSuccess && error == Error.None)
            throw new InvalidOperationException("失败的结果必须提供错误信息。");

        IsSuccess = isSuccess;
        Value = value;
        Error = error;
    }

    /// <summary>构造一个成功结果。</summary>
    public static Result<T> Success(T value) => new(true, value, Error.None);

    /// <summary>构造一个失败结果。</summary>
    public static Result<T> Failure(Error error) => new(false, default!, error);

    /// <summary>从 <see cref="Result{T}"/> 降级为无值 <see cref="Result"/>。</summary>
    public Result ToResult() => IsSuccess ? Result.Success() : Result.Failure(Error);

    /// <summary>模式匹配：成功拿值继续，失败转成另一种结果。</summary>
    public Result<TResult> Map<TResult>(Func<T, TResult> mapper) =>
        IsSuccess ? Result<TResult>.Success(mapper(Value)) : Result<TResult>.Failure(Error);

    /// <summary>模式匹配：成功走 onSuccess，失败走 onFailure。</summary>
    public TResult Match<TResult>(
        Func<T, TResult> onSuccess,
        Func<Error, TResult> onFailure) =>
        IsSuccess ? onSuccess(Value) : onFailure(Error);

    /// <summary>
    /// 链式绑定（flatMap）：成功则用 <paramref name="next"/> 继续推导下一个 Result，
    /// 失败则短路返回。Monad 风格，写业务流程时特别清爽。
    /// </summary>
    public Result<TNext> Bind<TNext>(Func<T, Result<TNext>> next) =>
        IsSuccess ? next(Value) : Result<TNext>.Failure(Error);

    /// <summary>允许隐式从 T 转成 Result{T}，写起来更省事。</summary>
    public static implicit operator Result<T>(T value) => Success(value);

    /// <summary>允许隐式从 Error 转成失败的 Result{T}。</summary>
    public static implicit operator Result<T>(Error error) => Failure(error);
}
