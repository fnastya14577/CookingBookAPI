using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeApi.Data;
using RecipeApi.Middleware;
using RecipeApi.Models;
using RecipeApi.Repositories;
using RecipeApi.Services;

// Создаём построитель и конфигурацию веб-приложения.
var builder = WebApplication.CreateBuilder(args);

// Подключаем Entity Framework Core к SQL Server по строке подключения из appsettings.json.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Регистрируем репозитории, Unit of Work и сервисы для внедрения зависимостей.
builder.Services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ICrudService<Category>, CategoryService>();
builder.Services.AddScoped<ICrudService<Recipe>, RecipeService>();
builder.Services.AddScoped<ICrudService<Ingredient>, IngredientService>();

// Подключаем контроллеры и единый формат ошибок валидации (400 Bad Request).
builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var problem = new ValidationProblemDetails(context.ModelState)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Bad Request",
            Detail = "Ошибки валидации",
            Instance = context.HttpContext.Request.Path.Value
        };
        problem.Extensions["traceId"] = Activity.Current?.Id ?? context.HttpContext.TraceIdentifier;
        var result = new BadRequestObjectResult(problem);
        result.ContentTypes.Add("application/problem+json");
        return result;
    };
});

// Подключаем описание и документацию маршрутов API через Swagger.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
    options.SwaggerDoc("v1", new() { Title = "Кулинарная книга — ПЗ 18", Version = "v1" }));

// Создаём приложение из настроенных сервисов.
var app = builder.Build();

// Добавляем в конвейер централизованный обработчик исключений.
app.UseMiddleware<ExceptionHandlingMiddleware>();
// Формируем стандартный JSON-ответ для HTTP-ошибок без собственного тела.
app.UseStatusCodePages(async context =>
{
    var http = context.HttpContext;
    await Results.Problem(
        statusCode: http.Response.StatusCode,
        instance: http.Request.Path.Value,
        extensions: new Dictionary<string, object?>
        {
            ["traceId"] = Activity.Current?.Id ?? http.TraceIdentifier
        }).ExecuteAsync(http);
});

// Включаем Swagger и его веб-интерфейс.
app.UseSwagger();
app.UseSwaggerUI();
// Перенаправляем корневой адрес приложения на Swagger.
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
// Подключаем маршруты контроллеров.
app.MapControllers();

// Подготавливаем базу данных перед запуском.
await DatabaseInitializer.InitializeAsync(app.Services);
// Запускаем веб-сервер для обработки запросов.
app.Run();
