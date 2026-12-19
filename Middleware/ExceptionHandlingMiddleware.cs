using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RecipeApi.Services;

namespace RecipeApi.Middleware;

/// <summary>
/// Централизованно обрабатывает исключения и формирует стандартные ответы API.
/// </summary>
public sealed class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    /// <summary>
    /// Передаёт запрос дальше и преобразует возникшие исключения в ProblemDetails.
    /// </summary>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // Клиент закрыл соединение — отправлять ответ уже не нужно.
        }
        catch (Exception exception)
        {
            if (context.Response.HasStarted)
                throw;

            var (status, title, detail) = exception switch
            {
                ApiException api => (api.StatusCode, GetTitle(api.StatusCode), api.Message),
                DbUpdateConcurrencyException => (409, "Conflict", "Запись была изменена другим запросом."),
                DbUpdateException { InnerException: SqlException { Number: 547 } } =>
                    (409, "Conflict", "Операция нарушает связи между таблицами."),
                _ => (500, "Internal Server Error", "Возникла внутренняя ошибка сервера.")
            };

            if (status >= 500)
                logger.LogError(exception, "Ошибка при обработке {Method} {Path}",
                    context.Request.Method, context.Request.Path);
            else
                logger.LogWarning("API {Status}: {Detail}", status, detail);

            context.Response.Clear();
            context.Response.StatusCode = status;
            var problem = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = detail,
                Instance = context.Request.Path.Value
            };
            problem.Extensions["traceId"] = Activity.Current?.Id ?? context.TraceIdentifier;
            await context.Response.WriteAsJsonAsync(problem,
                options: null, contentType: "application/problem+json",
                cancellationToken: context.RequestAborted);
        }
    }

    /// <summary>
    /// Возвращает текстовое название HTTP-ошибки по её коду.
    /// </summary>
    private static string GetTitle(int status) => status switch
    {
        400 => "Bad Request",
        404 => "Not Found",
        409 => "Conflict",
        _ => "Internal Server Error"
    };
}