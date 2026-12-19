using Microsoft.EntityFrameworkCore;

namespace RecipeApi.Data;

/// <summary>
/// Отвечает за подготовку базы при запуске приложения.
/// </summary>
public static class DatabaseInitializer
{
    /// <summary>
    /// Использует совместимую базу ПЗ17 или применяет миграции для новой установки.
    /// </summary>
    public static async Task InitializeAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<AppDbContext>>();

        if (await db.Database.CanConnectAsync())
        {
            var applied = (await db.Database.GetAppliedMigrationsAsync()).ToArray();
            var known = db.Database.GetMigrations().ToArray();
            if (applied.Any(x => x.EndsWith("_InitialCreate", StringComparison.Ordinal))
                && !applied.Any(x => known.Contains(x)))
            {
                // Проверяем доступность всех трёх таблиц с ожидаемыми столбцами.
                await db.Categories.AsNoTracking().Take(1).ToListAsync();
                await db.Recipes.AsNoTracking().Take(1).ToListAsync();
                await db.Ingredients.AsNoTracking().Take(1).ToListAsync();
                logger.LogInformation("Используется существующая база RecipeDb из ПЗ17. Схема не изменяется.");
                return;
            }
        }

        // Для чистой установки создаёт БД, таблицы и тестовые данные.
        await db.Database.MigrateAsync();
    }
}