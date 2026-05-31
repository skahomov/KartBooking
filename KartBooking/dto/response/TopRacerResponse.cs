namespace KartBooking.dto.response;

public record TopRacerResponse
{
    public string FullName { get; init; } = string.Empty;
    public int ActiveBookingsCount { get; init; }
}
