namespace KartBooking.dto.request;

public record PatchKartRequest
{
    public int? KartNum { get; init; }
    public int? HorsePower { get; init; }
    public Guid? TrackId { get; init; }
}
