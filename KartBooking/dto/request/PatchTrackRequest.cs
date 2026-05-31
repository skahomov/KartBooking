namespace KartBooking.dto.request;

public record PatchTrackRequest
{
    public string? Name { get; init; }
    public string? Description { get; init; }
    public string? Town { get; init; }
    public int? Length { get; init; }
}
