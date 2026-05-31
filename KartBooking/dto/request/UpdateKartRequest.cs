namespace KartBooking.dto.request;

public record UpdateKartRequest
{
    public int KartNum { get; init; }
    public int HorsePower { get; init; }
    public Guid TrackId { get; init; }
}
