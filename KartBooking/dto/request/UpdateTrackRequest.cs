namespace KartBooking.dto.request;

public record UpdateTrackRequest
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Town { get; init; } = string.Empty;
    public int Length { get; init; }
}
