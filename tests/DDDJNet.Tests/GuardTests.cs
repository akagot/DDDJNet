using DDDJNet.Shared.Common;

namespace DDDJNet.Tests;

/// <summary>
/// <see cref="Guard"/> 守护子句的单元测试 —— 保证各种异常路径都按预期触发。
/// </summary>
public sealed class GuardTests
{
    [Fact]
    public void AgainstNull_Should_Throw_When_Null()
    {
        string? input = null;
        Assert.Throws<ArgumentNullException>(() => Guard.AgainstNull(input));
    }

    [Fact]
    public void AgainstNull_Should_Return_Value_When_Not_Null()
    {
        var input = "hello";
        var result = Guard.AgainstNull(input);
        Assert.Equal(input, result);
    }

    [Fact]
    public void AgainstNullOrWhiteSpace_Should_Throw_For_Empty()
    {
        Assert.Throws<ArgumentException>(() => Guard.AgainstNullOrWhiteSpace(""));
        Assert.Throws<ArgumentException>(() => Guard.AgainstNullOrWhiteSpace("   "));
        Assert.Throws<ArgumentException>(() => Guard.AgainstNullOrWhiteSpace(null));
    }

    [Fact]
    public void AgainstEmpty_Should_Throw_For_Empty_Collection()
    {
        Assert.Throws<ArgumentException>(() => Guard.AgainstEmpty(Array.Empty<int>()));
        Assert.Throws<ArgumentException>(() => Guard.AgainstEmpty(new List<string>()));
    }

    [Fact]
    public void AgainstNegative_Should_Throw_For_Negative()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.AgainstNegative(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.AgainstNegative(-1L));
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.AgainstNegative(-0.01m));
    }

    [Fact]
    public void AgainstNegative_Should_Accept_Zero()
    {
        Assert.Equal(0, Guard.AgainstNegative(0));
        Assert.Equal(0L, Guard.AgainstNegative(0L));
    }

    [Fact]
    public void AgainstZeroOrNegative_Should_Throw_For_Zero()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.AgainstZeroOrNegative(0));
    }

    [Fact]
    public void AgainstDefault_Should_Throw_For_Default_Guid()
    {
        Assert.Throws<ArgumentException>(() => Guard.AgainstDefault(Guid.Empty));
    }

    [Fact]
    public void AgainstMaxLength_Should_Throw_When_Exceeds()
    {
        Assert.Throws<ArgumentException>(() => Guard.AgainstMaxLength("hello", 3));
    }

    [Fact]
    public void AgainstOutOfRange_Should_Throw_Outside_Range()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.AgainstOutOfRange(0, 1, 10));
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.AgainstOutOfRange(11, 1, 10));
    }

    [Fact]
    public void Against_Should_Throw_When_Condition_True()
    {
        Assert.Throws<ArgumentException>(() => Guard.Against(true, "should throw"));
    }

    [Fact]
    public void Against_Should_Not_Throw_When_Condition_False()
    {
        // Should not throw
        Guard.Against(false, "should not throw");
    }
}
