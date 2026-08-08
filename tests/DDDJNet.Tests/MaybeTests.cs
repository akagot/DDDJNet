using DDDJNet.Shared.Common;

namespace DDDJNet.Tests;

/// <summary>
/// <see cref="Maybe{T}"/> 的单元测试 —— 验证所有 Match / Map / Bind / Or 等操作的语义。
/// </summary>
public sealed class MaybeTests
{
    [Fact]
    public void Some_Should_HaveValue_True()
    {
        var maybe = Maybe.Some(42);
        Assert.True(maybe.HasValue);
        Assert.Equal(42, maybe.Value);
    }

    [Fact]
    public void None_Should_HaveValue_False()
    {
        var maybe = Maybe.None<int>();
        Assert.False(maybe.HasValue);
    }

    [Fact]
    public void None_Value_Should_Throw()
    {
        var maybe = Maybe.None<string>();
        Assert.Throws<InvalidOperationException>(() => _ = maybe.Value);
    }

    [Fact]
    public void Implicit_Conversion_From_Null_Should_Be_None()
    {
        string? input = null;
        Maybe<string> maybe = input;
        Assert.True(maybe.IsNone);
    }

    [Fact]
    public void Implicit_Conversion_From_Non_Null_Should_Be_Some()
    {
        string input = "hello";
        Maybe<string> maybe = input;
        Assert.True(maybe.HasValue);
        Assert.Equal("hello", maybe.Value);
    }

    [Fact]
    public void Match_Some_Should_Invoke_OnSome()
    {
        var maybe = Maybe.Some(5);
        var result = maybe.Match(
            onSome: v => v * 2,
            onNone: () => -1);
        Assert.Equal(10, result);
    }

    [Fact]
    public void Match_None_Should_Invoke_OnNone()
    {
        var maybe = Maybe.None<int>();
        var result = maybe.Match(
            onSome: v => v * 2,
            onNone: () => -1);
        Assert.Equal(-1, result);
    }

    [Fact]
    public void Map_Some_Should_Transform()
    {
        var maybe = Maybe.Some(5).Map(v => v.ToString());
        Assert.True(maybe.HasValue);
        Assert.Equal("5", maybe.Value);
    }

    [Fact]
    public void Map_None_Should_Stay_None()
    {
        var maybe = Maybe.None<int>().Map(v => v.ToString());
        Assert.True(maybe.IsNone);
    }

    [Fact]
    public void Bind_Some_Should_Chain()
    {
        var maybe = Maybe.Some(5).Bind(v => v > 0 ? Maybe.Some(v * 2) : Maybe.None<int>());
        Assert.Equal(10, maybe.Value);
    }

    [Fact]
    public void Bind_None_Should_Stay_None()
    {
        var maybe = Maybe.None<int>().Bind(v => Maybe.Some(v * 2));
        Assert.True(maybe.IsNone);
    }

    [Fact]
    public void Or_Should_Return_Alternative_When_None()
    {
        var maybe = Maybe.None<int>().Or(Maybe.Some(99));
        Assert.Equal(99, maybe.Value);
    }

    [Fact]
    public void Or_Should_Return_Self_When_Some()
    {
        var maybe = Maybe.Some(5).Or(Maybe.Some(99));
        Assert.Equal(5, maybe.Value);
    }

    [Fact]
    public void Equality_Should_Work()
    {
        var a = Maybe.Some(5);
        var b = Maybe.Some(5);
        var c = Maybe.Some(6);
        var d = Maybe.None<int>();

        Assert.Equal(a, b);
        Assert.NotEqual(a, c);
        Assert.NotEqual(a, d);
    }

    [Fact]
    public void From_Result_Success_Should_Be_Some()
    {
        var result = Result.Success(42);
        var maybe = Maybe<int>.From(result);
        Assert.True(maybe.HasValue);
        Assert.Equal(42, maybe.Value);
    }

    [Fact]
    public void From_Result_Failure_Should_Be_None()
    {
        var result = Result<int>.Failure(Error.NotFound("x", "not found"));
        var maybe = Maybe<int>.From(result);
        Assert.True(maybe.IsNone);
    }
}
