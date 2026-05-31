namespace KartBooking.dto.request;

/// <summary>
/// Запрос на обновление клиента (полная замена).
/// </summary>
public record UpdateCustomerRequest
{
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public DateOnly BirthDate { get; init; }
}