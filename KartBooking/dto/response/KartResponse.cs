namespace KartBooking.dto.response;

/// <summary>
/// Ответ с данными карта.
/// </summary>
public record KartResponse
{
    public Guid Id { get; init; }
    public int KartNum { get; init; }
    public int HorsePower { get; init; }
    public Guid TrackId { get; init; }
}