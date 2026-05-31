namespace KartBooking.dto.request;

/// <summary>
/// Запрос на создание клиента.
/// </summary>
public record CreateCustomerRequest
{
    /// <summary>Идентификатор (можно указать свой, иначе будет сгенерирован).</summary>
    public Guid? Id { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public DateOnly BirthDate { get; init; }
}