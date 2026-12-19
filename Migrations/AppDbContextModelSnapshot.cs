using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using RecipeApi.Data;

namespace RecipeApi.Migrations;

/// <summary>
/// Хранит снимок модели базы данных для механизма миграций EF Core.
/// </summary>
[DbContext(typeof(AppDbContext))]
public class AppDbContextModelSnapshot : ModelSnapshot
{
    /// <summary>
    /// Восстанавливает структуру модели из фиксированного снимка.
    /// </summary>
    protected override void BuildModel(ModelBuilder modelBuilder) =>
        InitialSqlServerModel.Build(modelBuilder);
}