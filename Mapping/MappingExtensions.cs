using RecipeApi.DTOs;
using RecipeApi.Models;

namespace RecipeApi.Mapping;

/// <summary>
/// Методы расширения для преобразования моделей в DTO и входных DTO в модели.
/// </summary>
public static class MappingExtensions
{
    /// <summary>
    /// Преобразует модель категории в DTO ответа.
    /// </summary>
    public static CategoryDto ToDto(this Category model) =>
        new(model.Id, model.Name);

    /// <summary>
    /// Преобразует модель рецепта в DTO ответа.
    /// </summary>
    public static RecipeDto ToDto(this Recipe model) =>
        new(model.Id, model.Name, model.CategoryId);

    /// <summary>
    /// Преобразует модель ингредиента в DTO ответа.
    /// </summary>
    public static IngredientDto ToDto(this Ingredient model) =>
        new(model.Id, model.Name, model.RecipeId);

    /// <summary>
    /// Создаёт модель категории из входного DTO.
    /// </summary>
    public static Category ToModel(this CategoryRequest dto) =>
        new() { Name = dto.Name };

    /// <summary>
    /// Создаёт модель рецепта из входного DTO.
    /// </summary>
    public static Recipe ToModel(this RecipeRequest dto) =>
        new() { Name = dto.Name, CategoryId = dto.CategoryId };

    /// <summary>
    /// Создаёт модель ингредиента из входного DTO.
    /// </summary>
    public static Ingredient ToModel(this IngredientRequest dto) =>
        new() { Name = dto.Name, RecipeId = dto.RecipeId };
}