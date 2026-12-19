using Microsoft.EntityFrameworkCore;
using RecipeApi.Models;
namespace RecipeApi.Data;
/// <summary>
/// Контекст Entity Framework Core для работы с базой кулинарной книги.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    /// <summary>
    /// Набор записей таблицы категорий.
    /// </summary>
    public DbSet<Category> Categories => Set<Category>();
    /// <summary>
    /// Набор записей таблицы рецептов.
    /// </summary>
    public DbSet<Recipe> Recipes => Set<Recipe>();
    /// <summary>
    /// Набор записей таблицы ингредиентов.
    /// </summary>
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();
    /// <summary>
    /// Настраивает таблицы, связи и начальные данные базы.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Category>().ToTable("Categories");
        b.Entity<Recipe>().ToTable("Recipes");
        b.Entity<Ingredient>().ToTable("Ingredients");
        b.Entity<Recipe>().HasOne(x => x.Category).WithMany().HasForeignKey(x => x.CategoryId);
        b.Entity<Ingredient>().HasOne(x => x.Recipe).WithMany().HasForeignKey(x => x.RecipeId);
        string[] categories = ["Супы", "Салаты", "Завтраки", "Десерты", "Гарниры"];
        string[] recipes = ["Тыквенный суп", "Овощной салат", "Овсяная каша", "Яблочный пирог", "Рис отварной"];
        string[] ingredients = ["Тыква", "Огурец", "Овсяные хлопья", "Яблоко", "Рис"];
        for (int i = 0; i < 5; i++)
        {
            b.Entity<Category>().HasData(new Category { Id = i + 1, Name = categories[i] });
            b.Entity<Recipe>().HasData(new { Id = i + 1, Name = recipes[i], CategoryId = i + 1 });
            b.Entity<Ingredient>().HasData(new { Id = i + 1, Name = ingredients[i], RecipeId = i + 1 });
        }
    }
}