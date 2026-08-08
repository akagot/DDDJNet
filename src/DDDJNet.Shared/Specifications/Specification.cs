using System.Linq.Expressions;

namespace DDDJNet.Shared.Specifications;

/// <summary>
/// 规约模式（Specification Pattern）—— 把"业务规则"抽象成可组合、可复用、可测试的一等公民。
/// <para>
/// 举个例子，与其在各个查询里到处写 <c>where x.IsActive &amp;&amp; x.Age &gt; 18</c>，
/// 不如把它们封装成 <c>ActiveSpec</c>、<c>AdultSpec</c>，再用 <c>ActiveSpec().And(AdultSpec())</c> 组合。
/// 规则越复杂，规约模式越香。
/// </para>
/// <para>
/// 同时实现了 <c>Expression</c> 版本，可直接喂给 EF Core 的 <c>IQueryable.Where</c>，做到"一套规则，领域层与仓储层通用"。
/// </para>
/// <para>
/// <b>注意</b>：本规约只用来表达<b>查询条件</b>，不建议用它封装"业务规则校验"（如 "用户能否下单"），
/// 那种应该走聚合根的业务方法 + Result 模式。理由可参考 ardalis/Specification 的官方立场。</para>
/// </summary>
/// <typeparam name="T">规约所约束的实体类型。</typeparam>
public abstract class Specification<T>
{
    /// <summary>子类提供具体的判定表达式。</summary>
    public abstract Expression<Func<T, bool>> ToExpression();

    /// <summary>对单个对象做内存判定。</summary>
    public bool IsSatisfiedBy(T entity) => ToExpression().Compile()(entity);

    /// <summary>逻辑与（AND）组合。</summary>
    public Specification<T> And(Specification<T> other) => new AndSpecification<T>(this, other);

    /// <summary>逻辑或（OR）组合。</summary>
    public Specification<T> Or(Specification<T> other) => new OrSpecification<T>(this, other);

    /// <summary>逻辑非（NOT）。</summary>
    public Specification<T> Not() => new NotSpecification<T>(this);
}

/// <summary>AND 组合规约。</summary>
internal sealed class AndSpecification<T>(Specification<T> left, Specification<T> right)
    : Specification<T>
{
    public override Expression<Func<T, bool>> ToExpression()
    {
        var leftExpr = left.ToExpression();
        var rightExpr = right.ToExpression();
        // 把两个表达式合并成一个：x => leftExpr(x) && rightExpr(x)
        var parameter = Expression.Parameter(typeof(T), "x");
        var body = Expression.AndAlso(
            Expression.Invoke(leftExpr, parameter),
            Expression.Invoke(rightExpr, parameter));
        return Expression.Lambda<Func<T, bool>>(body, parameter);
    }
}

/// <summary>OR 组合规约。</summary>
internal sealed class OrSpecification<T>(Specification<T> left, Specification<T> right)
    : Specification<T>
{
    public override Expression<Func<T, bool>> ToExpression()
    {
        var leftExpr = left.ToExpression();
        var rightExpr = right.ToExpression();
        var parameter = Expression.Parameter(typeof(T), "x");
        var body = Expression.OrElse(
            Expression.Invoke(leftExpr, parameter),
            Expression.Invoke(rightExpr, parameter));
        return Expression.Lambda<Func<T, bool>>(body, parameter);
    }
}

/// <summary>NOT 规约。</summary>
internal sealed class NotSpecification<T>(Specification<T> spec) : Specification<T>
{
    public override Expression<Func<T, bool>> ToExpression()
    {
        var expr = spec.ToExpression();
        var parameter = Expression.Parameter(typeof(T), "x");
        var body = Expression.Not(Expression.Invoke(expr, parameter));
        return Expression.Lambda<Func<T, bool>>(body, parameter);
    }
}

/// <summary>
/// 规约静态入口：从一段 <see cref="Expression{Func{T, Boolean}}"/> 快速构造规约。
/// 用法：<c>Specification&lt;Order&gt;.For(o =&gt; o.Status == OrderStatus.Paid)</c>
/// </summary>
public static class Specification
{
    /// <summary>从 Lambda 表达式快速构造规约。</summary>
    public static Specification<T> For<T>(Expression<Func<T, bool>> expression) =>
        new ExpressionSpecification<T>(expression);

    /// <summary>无匹配条件（恒真），常用作"全部"语义的占位符。</summary>
    public static Specification<T> All<T>() => new ExpressionSpecification<T>(_ => true);

    /// <summary>无匹配条件（恒假），常用作"不匹配"语义的占位符。</summary>
    public static Specification<T> None<T>() => new ExpressionSpecification<T>(_ => false);

    private sealed class ExpressionSpecification<T>(Expression<Func<T, bool>> expression)
        : Specification<T>
    {
        public override Expression<Func<T, bool>> ToExpression() => expression;
    }
}
