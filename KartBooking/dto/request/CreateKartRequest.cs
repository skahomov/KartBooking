namespace KartBooking.dto.request;

/// <summary>
/// Запрос на создание карта.
/// </summary>
public record CreateKartRequest
{
    public Guid? Id { get; init; }
    public int KartNum { get; init; }
    public int HorsePower { get; init; }
    public Guid TrackId { get; init; }
}