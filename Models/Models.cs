namespace RecipeApi.Models;

// Общие поля трёх сущностей; интерфейс не меняет структуру БД.
/// <summary>
/// Общий интерфейс для сущностей с идентификатором и названием.
/// </summary>
public interface IEntity
{
    /// <summary>
    /// Уникальный идентификатор записи.
    /// </summary>
    int Id { get; set; }
    /// <summary>
    /// Название записи.
    /// </summary>
    string Name { get; set; }
}

/// <summary>
/// Модель категории блюд.
/// </summary>
public class Category : IEntity
{
    /// <summary>
    /// Уникальный идентификатор записи.
    /// </summary>
    public int Id { get; set; }
    /// <summary>
    /// Название записи.
    /// </summary>
    public string Name { get; set; } = "";
}

/// <summary>
/// Модель рецепта, связанного с категорией.
/// </summary>
public class Recipe : IEntity
{
    /// <summary>
    /// Уникальный идентификатор записи.
    /// </summary>
    public int Id { get; set; }
    /// <summary>
    /// Название записи.
    /// </summary>
    public string Name { get; set; } = "";
    /// <summary>
    /// Внешний ключ категории, к которой относится рецепт.
    /// </summary>
    public int CategoryId { get; set; }
    /// <summary>
    /// Навигационное свойство связанной категории.
    /// </summary>
    public Category Category { get; set; } = null!;
}

/// <summary>
/// Модель ингредиента, связанного с рецептом.
/// </summary>
public class Ingredient : IEntity
{
    /// <summary>
    /// Уникальный идентификатор записи.
    /// </summary>
    public int Id { get; set; }
    /// <summary>
    /// Название записи.
    /// </summary>
    public string Name { get; set; } = "";
    /// <summary>
    /// Внешний ключ рецепта, к которому относится ингредиент.
    /// </summary>
    public int RecipeId { get; set; }
    /// <summary>
    /// Навигационное свойство связанного рецепта.
    /// </summary>
    public Recipe Recipe { get; set; } = null!;
}