namespace KartBooking.dto.request;

/// <summary>
/// Запрос на обновление клиента (частичная замена).
/// </summary>
public record PatchCustomerRequest
{
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public string? Email { get; init; }
    public DateOnly? BirthDate { get; init; }
}