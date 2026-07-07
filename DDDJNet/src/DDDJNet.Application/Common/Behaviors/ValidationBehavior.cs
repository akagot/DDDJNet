using FluentValidation;
using MediatR;

namespace DDDJNet.Application.Common.Behaviors;

/// <summary>
/// 校验管道行为：在 Handler 执行前，自动用 FluentValidation 校验请求。
/// 这样 Handler 里就不用写一堆 if 校验了——校验逻辑集中在 Validator，干净又可复用。
/// <para>校验失败抛 <see cref="ValidationException"/>，由 API 层统一捕获转 400。</para>
/// </summary>
public sealed class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators) => _validators = validators;

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        // 没有注册任何 Validator，直接放行，零开销。
        if (!_validators.Any()) return await next();

        var context = new ValidationContext<TRequest>(request);
        // 并行跑所有 Validator，收集结果。
        var results = await Task.WhenAll(_validators.Select(v => v.ValidateAsync(context, cancellationToken)));
        var failures = results.SelectMany(r => r.Errors).Where(f => f is not null).ToList();

        if (failures.Count != 0)
            throw new Application.Common.Exceptions.ValidationException(
                "validation.failed",
                string.Join(" | ", failures.Select(f => f.ErrorMessage)));

        return await next();
    }
}
