using Microsoft.AspNetCore.Mvc;
using RecipeApi.DTOs;
using RecipeApi.Mapping;
using RecipeApi.Models;
using RecipeApi.Services;

namespace RecipeApi.Controllers;

/// <summary>
/// Контроллер для управления категориями блюд через HTTP-запросы.
/// </summary>
[ApiController]
[Route("api/categories")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
public class CategoriesController(ICrudService<Category> service) : ControllerBase
{
    /// <summary>
    /// Возвращает список всех категорий и код 200.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(CategoryDto[]), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAll(CancellationToken ct)
    {
        var models = await service.GetAllAsync(ct);
        return Ok(models.Select(x => x.ToDto()).ToList());
    }

    /// <summary>
    /// Возвращает категорию по ID. Если запись не найдена, возникает ошибка 404.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoryDto>> GetById(int id, CancellationToken ct)
    {
        var model = await service.GetByIdAsync(id, ct);
        return Ok(model.ToDto());
    }

    /// <summary>
    /// Создаёт новую запись и возвращает код 201 с адресом созданного ресурса.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CategoryDto>> Create([FromBody] CategoryRequest request, CancellationToken ct)
    {
        var model = await service.CreateAsync(request.ToModel(), ct);
        return CreatedAtAction(nameof(GetById), new { id = model.Id }, model.ToDto());
    }

    /// <summary>
    /// Обновляет существующую запись по ID и возвращает результат с кодом 200.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoryDto>> Update(int id, [FromBody] CategoryRequest request, CancellationToken ct)
    {
        var model = await service.UpdateAsync(id, request.ToModel(), ct);
        return Ok(model.ToDto());
    }

    /// <summary>
    /// Удаляет запись по ID и возвращает код 204 без тела ответа.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await service.DeleteAsync(id, ct);
        return NoContent();
    }
}