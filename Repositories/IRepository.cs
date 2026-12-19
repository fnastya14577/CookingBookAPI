using System.Linq.Expressions;
using RecipeApi.Models;

namespace RecipeApi.Repositories;

/// <summary>
/// Описывает общие операции репозитория для любой сущности.
/// </summary>
public interface IRepository<T> where T : class, IEntity
{
    /// <summary>
    /// Получает список всех записей.
    /// </summary>
    Task<List<T>> GetAllAsync(CancellationToken ct);
    /// <summary>
    /// Находит запись по ID или возвращает null.
    /// </summary>
    Task<T?> GetByIdAsync(int id, CancellationToken ct);
    /// <summary>
    /// Проверяет наличие записей, соответствующих условию.
    /// </summary>
    Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate, CancellationToken ct);
    /// <summary>
    /// Добавляет запись для последующего сохранения.
    /// </summary>
    void Add(T entity);
    /// <summary>
    /// Помечает запись для удаления.
    /// </summary>
    void Remove(T entity);
}

/// <summary>
/// Описывает сохранение изменений, выполненных через репозитории.
/// </summary>
public interface IUnitOfWork
{
    /// <summary>
    /// Сохраняет изменения в базе данных.
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken ct);
}