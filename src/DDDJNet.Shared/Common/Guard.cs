using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace DDDJNet.Shared.Common;

/// <summary>
/// 守护子句(Guard Clauses) —— 框架统一的"参数合法性"检查工具。
/// <para>
/// 比写满屏 <c>if (x is null) throw new ArgumentNullException(nameof(x));</c> 优雅得多，
/// 一行搞定、调试栈友好、还能在测试里精准断言。</para>
/// <para>
/// 灵感来自 Ardalis.GuardClauses，但更精简、零依赖。</para>
/// </summary>
/// <remarks>
/// <para>使用示例：</para>
/// <code>
/// public Order(CustomerId customerId, Money total)
/// {
///     CustomerId = Guard.AgainstDefault(customerId);
///     Total = Guard.AgainstNegative(total.Amount, nameof(total));
/// }
/// </code>
/// </remarks>
public static class Guard
{
    /// <summary>不能为 null。</summary>
    public static T AgainstNull<T>(T? value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : class
    {
        if (value is null)
            throw new ArgumentNullException(paramName);
        return value;
    }

    /// <summary>不能为 null（结构体 + Nullable 友好）。</summary>
    public static T? AgainstNull<T>(T? value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : struct
    {
        if (value is null)
            throw new ArgumentNullException(paramName);
        return value;
    }

    /// <summary>字符串不能为空或全空白。</summary>
    public static string AgainstNullOrWhiteSpace(
        string? value,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("参数不能为 null/空字符串/全空白。", paramName);
        return value;
    }

    /// <summary>集合不能为空。</summary>
    public static IEnumerable<T> AgainstEmpty<T>(
        IEnumerable<T>? value,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        if (value is null)
            throw new ArgumentNullException(paramName);
        if (!value.Any())
            throw new ArgumentException("集合不能为空。", paramName);
        return value;
    }

    /// <summary>不能为默认值(0/Empty/...)。</summary>
    public static T AgainstDefault<T>(T value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : struct, IEquatable<T>
    {
        if (value.Equals(default))
            throw new ArgumentException($"参数不能是默认值。", paramName);
        return value;
    }

    /// <summary>数字不能为负。</summary>
    public static int AgainstNegative(int value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        if (value < 0)
            throw new ArgumentOutOfRangeException(paramName, value, "参数不能为负数。");
        return value;
    }

    /// <summary>数字不能为负。</summary>
    public static long AgainstNegative(long value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        if (value < 0)
            throw new ArgumentOutOfRangeException(paramName, value, "参数不能为负数。");
        return value;
    }

    /// <summary>数字不能为负。</summary>
    public static decimal AgainstNegative(decimal value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        if (value < 0)
            throw new ArgumentOutOfRangeException(paramName, value, "参数不能为负数。");
        return value;
    }

    /// <summary>数字必须为正数(&gt; 0)。</summary>
    public static int AgainstZeroOrNegative(int value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        if (value <= 0)
            throw new ArgumentOutOfRangeException(paramName, value, "参数必须为正数。");
        return value;
    }

    /// <summary>数字必须为正数(&gt; 0)。</summary>
    public static decimal AgainstZeroOrNegative(decimal value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        if (value <= 0)
            throw new ArgumentOutOfRangeException(paramName, value, "参数必须为正数。");
        return value;
    }

    /// <summary>字符串长度不能超过上限(防 DoS/超长字段)。</summary>
    public static string AgainstMaxLength(
        string? value,
        int maxLength,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        if (value is not null && value.Length > maxLength)
            throw new ArgumentException($"参数长度不能超过 {maxLength} 个字符。", paramName);
        return value ?? string.Empty;
    }

    /// <summary>数字必须在指定范围内。</summary>
    public static int AgainstOutOfRange(
        int value,
        int min,
        int max,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        if (value < min || value > max)
            throw new ArgumentOutOfRangeException(paramName, value, $"参数必须在 [{min}, {max}] 范围内。");
        return value;
    }

    /// <summary>条件必须成立，否则抛 <see cref="ArgumentException"/>。</summary>
    public static void Against(
        bool condition,
        string message,
        [CallerArgumentExpression(nameof(condition))] string? paramName = null)
    {
        if (condition)
            throw new ArgumentException(message, paramName);
    }

    /// <summary>
    /// 仅在 Debug 模式下执行的断言。Release 下完全无开销，放心写。
    /// </summary>
    [Conditional("DEBUG")]
    public static void DebugAssert(bool condition, string? message = null)
    {
        if (!condition) throw new InvalidOperationException(message ?? "Debug 断言失败。");
    }
}
