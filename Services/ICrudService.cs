using RecipeApi.Models;

namespace RecipeApi.Services;

/// <summary>
/// Интерфейс сервиса, описывающий основные операции CRUD.
/// </summary>
public interface ICrudService<T> where T : class, IEntity
{
    /// <summary>
    /// Получает все записи.
    /// </summary>
    Task<List<T>> GetAllAsync(CancellationToken ct);
    /// <summary>
    /// Получает запись по идентификатору.
    /// </summary>
    Task<T> GetByIdAsync(int id, CancellationToken ct);
    /// <summary>
    /// Создаёт новую запись.
    /// </summary>
    Task<T> CreateAsync(T model, CancellationToken ct);
    /// <summary>
    /// Обновляет запись по идентификатору.
    /// </summary>
    Task<T> UpdateAsync(int id, T model, CancellationToken ct);
    /// <summary>
    /// Удаляет запись по идентификатору.
    /// </summary>
    Task DeleteAsync(int id, CancellationToken ct);
}
