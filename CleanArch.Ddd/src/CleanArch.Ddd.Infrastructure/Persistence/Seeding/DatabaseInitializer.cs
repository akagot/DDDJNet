using CleanArch.Ddd.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CleanArch.Ddd.Infrastructure.Persistence.Seeding;

/// <summary>
/// 数据库初始化器。在应用启动时执行：
/// 1) Migrate（生产建议使用脚本而非 EnsureCreated/Migrate）
/// 2) 种子数据
/// </summary>
public sealed class DatabaseInitializer
{
    private readonly AppDbContext _context;
    private readonly ILogger<DatabaseInitializer> _logger;

    public DatabaseInitializer(AppDbContext context, ILogger<DatabaseInitializer> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (_context.Database.IsRelational())
            {
                await _context.Database.MigrateAsync(cancellationToken);
            }

            await SeedAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "数据库初始化失败");
            throw;
        }
    }

    private async Task SeedAsync(CancellationToken cancellationToken)
    {
        if (await _context.Products.AnyAsync(cancellationToken))
        {
            return;
        }

        var now = DateTimeOffset.UtcNow;
        // 仅作为示例：实际种子数据应通过专门 Seeder 类组织
        _logger.LogInformation("种子数据为空，跳过示例种子");
        await _context.SaveChangesAsync(cancellationToken);
    }
}
