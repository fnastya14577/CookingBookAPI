using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using RecipeApi.Data;
using RecipeApi.Models;

namespace RecipeApi.Repositories;

/// <summary>
/// Универсальный репозиторий для работы с сущностями через Entity Framework Core.
/// </summary>
public class EfRepository<T>(AppDbContext db) : IRepository<T> where T : class, IEntity
{
    /// <summary>
    /// Получает все записи по возрастанию ID без отслеживания изменений.
    /// </summary>
    public Task<List<T>> GetAllAsync(CancellationToken ct) =>
        db.Set<T>().AsNoTracking().OrderBy(x => EF.Property<int>(x, nameof(IEntity.Id))).ToListAsync(ct);

    // Объект отслеживается EF: его можно изменить и сохранить через UnitOfWork.
    /// <summary>
    /// Ищет запись по ID с отслеживанием изменений.
    /// </summary>
    public async Task<T?> GetByIdAsync(int id, CancellationToken ct) =>
        await db.Set<T>().FindAsync(new object[] { id }, ct);

    /// <summary>
    /// Проверяет существование записи по заданному условию.
    /// </summary>
    public Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate, CancellationToken ct) =>
        db.Set<T>().AnyAsync(predicate, ct);

    /// <summary>
    /// Добавляет сущность в контекст для последующего сохранения.
    /// </summary>
    public void Add(T entity) => db.Set<T>().Add(entity);

    /// <summary>
    /// Помечает сущность на удаление при сохранении изменений.
    /// </summary>
    public void Remove(T entity) => db.Set<T>().Remove(entity);
}

/// <summary>
/// Класс для сохранения общих изменений репозиториев в базе.
/// </summary>
public class UnitOfWork(AppDbContext db) : IUnitOfWork
{
    /// <summary>
    /// Асинхронно сохраняет изменения и возвращает количество затронутых записей состояния.
    /// </summary>
    public Task<int> SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}