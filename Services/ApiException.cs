namespace RecipeApi.Services;

/// <summary>
/// Исключение API с сообщением и HTTP-кодом ошибки.
/// </summary>
public sealed class ApiException(int statusCode, string message) : Exception(message)
{
    /// <summary>
    /// HTTP-код, который будет возвращён клиенту при обработке исключения.
    /// </summary>
    public int StatusCode { get; } = statusCode;
}