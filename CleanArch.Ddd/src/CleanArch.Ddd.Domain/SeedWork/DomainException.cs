namespace CleanArch.Ddd.Domain.SeedWork;

/// <summary>
/// 领域异常基类。用于在领域层显式表达业务规则违反。
/// </summary>
public class DomainException : Exception
{
    public string Code { get; }

    public DomainException(string message, string code = "DOMAIN_ERROR")
        : base(message)
    {
        Code = code;
    }

    public DomainException(string message, Exception innerException, string code = "DOMAIN_ERROR")
        : base(message, innerException)
    {
        Code = code;
    }

    public static void When(bool invalid, string message, string code = "DOMAIN_ERROR")
    {
        if (invalid)
        {
            throw new DomainException(message, code);
        }
    }
}
