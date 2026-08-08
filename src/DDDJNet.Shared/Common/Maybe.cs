namespace DDDJNet.Shared.Common;

/// <summary>
/// Maybe&lt;T&gt; —— 处理"可能存在、可能不存在"的场景，比 <c>null</c> 表达力更强。
/// <para>
/// 在 DDD 中,Lookup / TryGet 模式(比如"按 Id 查找一个聚合")应该返回 <see cref="Maybe{T}"/>,
/// 强迫调用者显式处理"找不到"的情况 —— 比 <c>Customer? customer = repo.Get(id); if (customer != null) ...</c> 更安全。</para>
/// <para>
/// 灵感来自 Vladimir Khorikov / Sprache / Functional DDD 社区。</para>
/// </summary>
/// <typeparam name="T">可能存在的值的类型。</typeparam>
/// <remarks>
/// <para>使用示例：</para>
/// <code>
/// public Maybe&lt;Order&gt; FindById(OrderId id) => _orders.TryGetValue(id, out var o) ? o : Maybe.None;
///
/// var maybe = repo.FindById(id);
/// maybe.Match(
///     onSome: o  => Console.WriteLine($"找到订单 {o.Id}"),
///     onNone: () => Console.WriteLine("订单不存在")
/// );
/// </code>
/// </remarks>
public readonly struct Maybe<T> : IEquatable<Maybe<T>>
{
    private readonly T? _value;
    private readonly bool _hasValue;

    private Maybe(T? value, bool hasValue)
    {
        _value = value;
        _hasValue = hasValue;
    }

    /// <summary>当前 Maybe 是否包含值。</summary>
    public bool HasValue => _hasValue;

    /// <summary>当前 Maybe 是否为空。</summary>
    public bool IsNone => !_hasValue;

    /// <summary>取值;空时抛 <see cref="InvalidOperationException"/>,请先判断 <see cref="HasValue"/>。</summary>
    public T Value => _hasValue
        ? _value!
        : throw new InvalidOperationException("Maybe 为空,不能读取 Value。");

    /// <summary>无值的 Maybe 实例。</summary>
    public static Maybe<T> None => default;

    /// <summary>构造一个含值的 Maybe。</summary>
    public static Maybe<T> Some(T value) => new(value, true);

    /// <summary>从 nullable 引用隐式构造(Some(x) / None)。</summary>
    public static implicit operator Maybe<T>(T? value) => value is null ? None : Some(value);

    /// <summary>从 <see cref="Result{T}"/> 降级:成功取 Some,失败取 None(舍弃 Error)。</summary>
    public static Maybe<T> From(Result<T> result) => result.IsSuccess ? Some(result.Value) : None;

    /// <summary>模式匹配:有值走 onSome,无值走 onNone。</summary>
    public TResult Match<TResult>(Func<T, TResult> onSome, Func<TResult> onNone) =>
        _hasValue ? onSome(_value!) : onNone();

    /// <summary>模式匹配(Action 版本,无返回值)。</summary>
    public void Match(Action<T> onSome, Action onNone)
    {
        if (_hasValue) onSome(_value!);
        else onNone();
    }

    /// <summary>有值时用 mapper 转成另一种类型,无值时返回 <see cref="Maybe{TResult}.None"/>。</summary>
    public Maybe<TResult> Map<TResult>(Func<T, TResult> mapper) =>
        _hasValue ? Maybe<TResult>.Some(mapper(_value!)) : Maybe<TResult>.None;

    /// <summary>有值时用 binder 继续推导出下一个 Maybe,无值时返回 <see cref="Maybe{TResult}.None"/>。</summary>
    public Maybe<TResult> Bind<TResult>(Func<T, Maybe<TResult>> binder) =>
        _hasValue ? binder(_value!) : Maybe<TResult>.None;

    /// <summary>无值时回退到 alternative。</summary>
    public Maybe<T> Or(Maybe<T> alternative) => _hasValue ? this : alternative;

    /// <summary>无值时用 factory 兜底。</summary>
    public Maybe<T> Or(Func<Maybe<T>> factory) => _hasValue ? this : factory();

    /// <summary>无值时抛 <paramref name="exception"/>。</summary>
    public T OrThrow(Func<Exception> exception) => _hasValue ? _value! : throw exception();

    public bool Equals(Maybe<T> other) => _hasValue == other._hasValue && EqualityComparer<T?>.Default.Equals(_value, other._value);

    public override bool Equals(object? obj) => obj is Maybe<T> other && Equals(other);

    public override int GetHashCode() => HashCode.Combine(_value, _hasValue);

    public static bool operator ==(Maybe<T> left, Maybe<T> right) => left.Equals(right);
    public static bool operator !=(Maybe<T> left, Maybe<T> right) => !left.Equals(right);

    public override string ToString() => _hasValue ? $"Some({_value})" : "None";
}

/// <summary>
/// <see cref="Maybe{T}"/> 的静态工厂。
/// </summary>
public static class Maybe
{
    /// <summary>空 Maybe。</summary>
    public static Maybe<T> None<T>() => Maybe<T>.None;

    /// <summary>含值 Maybe。</summary>
    public static Maybe<T> Some<T>(T value) => Maybe<T>.Some(value);

    /// <summary>从可能为 null 的引用生成 Maybe(非空=Some,null=None)。</summary>
    public static Maybe<T> From<T>(T? value) where T : class => value is null ? Maybe<T>.None : Maybe<T>.Some(value);
}
