using RecipeApi.Models;
using RecipeApi.Repositories;

namespace RecipeApi.Services;

/// <summary>
/// Сервис категорий, использующий общую CRUD-логику.
/// </summary>
public class CategoryService(
    IRepository<Category> categories,
    IRepository<Recipe> recipes,
    IUnitOfWork unitOfWork)
    : CrudService<Category>(categories, unitOfWork, "Категория")
{
    /// <summary>
    /// Запрещает удалять категорию, пока в ней есть рецепты.
    /// </summary>
    protected override async Task ValidateDeleteAsync(Category model, CancellationToken ct)
    {
        if (await recipes.ExistsAsync(x => x.CategoryId == model.Id, ct))
            throw new ApiException(StatusCodes.Status409Conflict,
                "Нельзя удалить категорию, пока в ней есть рецепты.");
    }
}

/// <summary>
/// Сервис рецептов с проверкой связанных категорий и ингредиентов.
/// </summary>
public class RecipeService(
    IRepository<Recipe> recipes,
    IRepository<Category> categories,
    IRepository<Ingredient> ingredients,
    IUnitOfWork unitOfWork)
    : CrudService<Recipe>(recipes, unitOfWork, "Рецепт")
{
    /// <summary>
    /// Проверяет существование категории перед созданием или изменением рецепта.
    /// </summary>
    protected override async Task ValidateRelationsAsync(Recipe model, CancellationToken ct)
    {
        if (!await categories.ExistsAsync(x => x.Id == model.CategoryId, ct))
            throw new ApiException(StatusCodes.Status400BadRequest,
                $"Категория с ID {model.CategoryId} не существует.");
    }

    /// <summary>
    /// Запрещает удалять рецепт, пока в нём есть ингредиенты.
    /// </summary>
    protected override async Task ValidateDeleteAsync(Recipe model, CancellationToken ct)
    {
        if (await ingredients.ExistsAsync(x => x.RecipeId == model.Id, ct))
            throw new ApiException(StatusCodes.Status409Conflict,
                "Нельзя удалить рецепт, пока в нём есть ингредиенты.");
    }

    /// <summary>
    /// Обновляет ID связанной категории у существующего рецепта.
    /// </summary>
    protected override void CopyRelations(Recipe source, Recipe target) =>
        target.CategoryId = source.CategoryId;
}

/// <summary>
/// Сервис ингредиентов с проверкой связи с рецептом.
/// </summary>
public class IngredientService(
    IRepository<Ingredient> ingredients,
    IRepository<Recipe> recipes,
    IUnitOfWork unitOfWork)
    : CrudService<Ingredient>(ingredients, unitOfWork, "Ингредиент")
{
    /// <summary>
    /// Проверяет существование рецепта перед созданием или изменением ингредиента.
    /// </summary>
    protected override async Task ValidateRelationsAsync(Ingredient model, CancellationToken ct)
    {
        if (!await recipes.ExistsAsync(x => x.Id == model.RecipeId, ct))
            throw new ApiException(StatusCodes.Status400BadRequest,
                $"Рецепт с ID {model.RecipeId} не существует.");
    }

    /// <summary>
    /// Обновляет ID связанного рецепта у существующего ингредиента.
    /// </summary>
    protected override void CopyRelations(Ingredient source, Ingredient target) =>
        target.RecipeId = source.RecipeId;
}