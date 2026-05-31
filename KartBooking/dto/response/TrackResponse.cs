namespace KartBooking.dto.response;

/// <summary>
/// Ответ с данными трека.
/// </summary>
public record TrackResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Town { get; init; } = string.Empty;
    public int Length { get; init; }
}