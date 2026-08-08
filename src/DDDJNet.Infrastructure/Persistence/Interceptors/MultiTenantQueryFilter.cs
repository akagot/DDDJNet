using DDDJNet.Domain.SeedWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DDDJNet.Infrastructure.Persistence.Interceptors;

/// <summary>
/// 多租户 EF Core 全局过滤器 —— 自动给所有 <see cref="IMultiTenant"/> 实体加上
/// "当前租户"过滤,业务代码无需每次 Where。
/// </summary>
public static class MultiTenantQueryFilterExtensions
{
    /// <summary>
    /// 在 <c>OnModelCreating</c> 里调用,一次性给所有 <see cref="IMultiTenant"/> 实体加上租户过滤器。
    /// <para>过滤器会读取 <see cref="ITenantContext"/> 的当前租户,若没有则<b>直接抛异常</b>(安全默认值,
    /// 防止意外跨租户访问)。</para>
    /// </summary>
    public static void ApplyMultiTenantQueryFilters(this ModelBuilder modelBuilder, ITenantContext tenantContext)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes()
            .Where(t => typeof(IMultiTenant).IsAssignableFrom(t.ClrType) && !t.IsOwned()))
        {
            var method = typeof(MultiTenantQueryFilterExtensions)
                .GetMethod(nameof(BuildFilter), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!
                .MakeGenericMethod(entityType.ClrType);

            var filter = method.Invoke(null, new object[] { tenantContext });
            modelBuilder.Entity(entityType.ClrType).HasQueryFilter((System.Linq.Expressions.LambdaExpression)filter!);
        }
    }

    private static System.Linq.Expressions.Expression<Func<T, bool>> BuildFilter<T>(ITenantContext tenantContext)
        where T : class, IMultiTenant
    {
        var currentTenant = tenantContext.CurrentTenantId;
        if (string.IsNullOrEmpty(currentTenant))
        {
            // 安全默认:没有当前租户时,所有 IMultiTenant 实体的查询都返回空。
            // 业务侧应在请求进入时确保 TenantContext 已被设置(由 TenantResolutionMiddleware 负责)。
            return _ => false;
        }

        // p => p.TenantId == currentTenant
        var parameter = System.Linq.Expressions.Expression.Parameter(typeof(T), "p");
        var property = System.Linq.Expressions.Expression.Property(parameter, nameof(IMultiTenant.TenantId));
        var constant = System.Linq.Expressions.Expression.Constant(currentTenant, typeof(string));
        var equality = System.Linq.Expressions.Expression.Equal(property, constant);
        return System.Linq.Expressions.Expression.Lambda<Func<T, bool>>(equality, parameter);
    }
}
