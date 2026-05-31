namespace KartBooking.dto.response;

/// <summary>
/// Стандартный ответ об ошибке API.
/// </summary>
public record ErrorResponse
{
    public string Message { get; init; } = string.Empty;
}