namespace KartBooking.dto.request;

/// <summary>
/// Запрос на создание трека.
/// </summary>
public record CreateTrackRequest
{
    public Guid? Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Town { get; init; } = string.Empty;
    public int Length { get; init; }
}