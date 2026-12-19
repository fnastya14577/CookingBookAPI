using System.ComponentModel.DataAnnotations;

namespace RecipeApi.DTOs;

// Идентификаторы выдаются сервером и отсутствуют во входных DTO.
/// <summary>
/// DTO для передачи ID и названия категории в ответе API.
/// </summary>
public record CategoryDto(int Id, string Name);
/// <summary>
/// DTO рецепта с ID, названием и ID категории.
/// </summary>
public record RecipeDto(int Id, string Name, int CategoryId);
/// <summary>
/// DTO ингредиента с ID, названием и ID рецепта.
/// </summary>
public record IngredientDto(int Id, string Name, int RecipeId);

/// <summary>
/// Входные данные для создания или изменения категории.
/// </summary>
public class CategoryRequest
{
    /// <summary>
    /// Обязательное название длиной не более 200 символов.
    /// </summary>
    [Required(ErrorMessage = "Укажите название категории.")]
    [StringLength(200, ErrorMessage = "Название не должно превышать 200 символов.")]
    public string Name { get; set; } = "";
}

/// <summary>
/// Входные данные для создания или изменения рецепта.
/// </summary>
public class RecipeRequest
{
    /// <summary>
    /// Обязательное название длиной не более 200 символов.
    /// </summary>
    [Required(ErrorMessage = "Укажите название рецепта.")]
    [StringLength(200, ErrorMessage = "Название не должно превышать 200 символов.")]
    public string Name { get; set; } = "";

    /// <summary>
    /// Положительный идентификатор категории рецепта.
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Укажите положительный ID категории.")]
    public int CategoryId { get; set; }
}

/// <summary>
/// Входные данные для создания или изменения ингредиента.
/// </summary>
public class IngredientRequest
{
    /// <summary>
    /// Обязательное название длиной не более 200 символов.
    /// </summary>
    [Required(ErrorMessage = "Укажите название ингредиента.")]
    [StringLength(200, ErrorMessage = "Название не должно превышать 200 символов.")]
    public string Name { get; set; } = "";

    /// <summary>
    /// Положительный идентификатор рецепта ингредиента.
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Укажите положительный ID рецепта.")]
    public int RecipeId { get; set; }
}