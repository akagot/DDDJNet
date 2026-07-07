using System.Text.RegularExpressions;
using DDDJNet.Domain.SeedWork;

namespace DDDJNet.Domain.Ordering.Customers;

/// <summary>
/// 邮箱值对象。把"邮箱合法性"这层校验内聚到值对象里，
/// 这样任何地方拿到一个 <c>Email</c> 都能确信它一定是合法的——"无效邮箱"根本无法存在。
/// <para>这就是值对象的魔力：让非法状态不可表达（make illegal states unrepresentable）。</para>
/// </summary>
public sealed partial class Email : ValueObject
{
    private static readonly Regex EmailRegex = MyEmailRegex();

    /// <summary>邮箱字符串。</summary>
    public string Value { get; }

    private Email(string value) => Value = value;

    /// <summary>工厂方法：校验通过才创建，否则抛异常。</summary>
    public static Email Create(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("邮箱不能为空。", nameof(email));

        email = email.Trim().ToLowerInvariant();
        if (!EmailRegex.IsMatch(email))
            throw new ArgumentException($"'{email}' 不是合法的邮箱地址。", nameof(email));

        return new Email(email);
    }

    /// <summary>尝试创建，不抛异常（适合从外部输入柔性处理）。</summary>
    public static bool TryCreate(string? email, out Email? result)
    {
        try
        {
            result = Create(email ?? string.Empty);
            return true;
        }
        catch
        {
            result = null;
            return false;
        }
    }

    protected override IEnumerable<object?> GetEqualityComponents() { yield return Value; }

    public override string ToString() => Value;

    // 使用源生成器编译正则，运行时零开销（.NET 7+ 特性）。
    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase, "zh-CN")]
    private static partial Regex MyEmailRegex();
}
