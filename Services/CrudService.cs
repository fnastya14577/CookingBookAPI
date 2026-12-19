using RecipeApi.Models;
using RecipeApi.Repositories;

namespace RecipeApi.Services;

/// <summary>
/// Базовый сервис с общей логикой создания, получения, обновления и удаления сущностей.
/// </summary>
public abstract class CrudService<T>(
    IRepository<T> repository,
    IUnitOfWork unitOfWork,
    string entityName) : ICrudService<T> where T : class, IEntity
{
    /// <summary>
    /// Возвращает все записи из репозитория.
    /// </summary>
    public Task<List<T>> GetAllAsync(CancellationToken ct) =>
        repository.GetAllAsync(ct);

    /// <summary>
    /// Возвращает запись по ID или создаёт исключение с кодом 404.
    /// </summary>
    public async Task<T> GetByIdAsync(int id, CancellationToken ct) =>
        await repository.GetByIdAsync(id, ct)
        ?? throw new ApiException(StatusCodes.Status404NotFound,
            $"{entityName} с ID {id} не найден(а).");

    /// <summary>
    /// Проверяет данные, добавляет запись и сохраняет изменения.
    /// </summary>
    public async Task<T> CreateAsync(T model, CancellationToken ct)
    {
        ValidateName(model);
        await ValidateRelationsAsync(model, ct);
        repository.Add(model);
        await unitOfWork.SaveChangesAsync(ct);
        return model;
    }

    /// <summary>
    /// Находит запись, проверяет новые данные, обновляет её и сохраняет изменения.
    /// </summary>
    public async Task<T> UpdateAsync(int id, T model, CancellationToken ct)
    {
        var existing = await GetByIdAsync(id, ct);
        ValidateName(model);
        await ValidateRelationsAsync(model, ct);
        existing.Name = model.Name;
        CopyRelations(model, existing);
        await unitOfWork.SaveChangesAsync(ct);
        return existing;
    }

    /// <summary>
    /// Проверяет возможность удаления, удаляет запись и сохраняет изменения.
    /// </summary>
    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var existing = await GetByIdAsync(id, ct);
        await ValidateDeleteAsync(existing, ct);
        repository.Remove(existing);
        await unitOfWork.SaveChangesAsync(ct);
    }

    /// <summary>
    /// Проверяет обязательность названия и длину до 200 символов, удаляет крайние пробелы.
    /// </summary>
    private static void ValidateName(T model)
    {
        if (string.IsNullOrWhiteSpace(model.Name) || model.Name.Trim().Length > 200)
            throw new ApiException(StatusCodes.Status400BadRequest,
                "Название обязательно и должно содержать не более 200 символов.");
        model.Name = model.Name.Trim();
    }

    /// <summary>
    /// Позволяет дочерним сервисам проверять связи между сущностями.
    /// </summary>
    protected virtual Task ValidateRelationsAsync(T model, CancellationToken ct) =>
        Task.CompletedTask;

    /// <summary>
    /// Позволяет дочерним сервисам проверять возможность удаления.
    /// </summary>
    protected virtual Task ValidateDeleteAsync(T model, CancellationToken ct) =>
        Task.CompletedTask;

    /// <summary>
    /// Позволяет дочерним сервисам обновлять внешние ключи сущности.
    /// </summary>
    protected virtual void CopyRelations(T source, T target) { }
}