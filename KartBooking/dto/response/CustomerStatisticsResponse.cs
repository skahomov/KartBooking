namespace KartBooking.dto.response;

public record CustomerStatisticsResponse
{
    public string FullName { get; init; } = string.Empty;
    public int ActiveBookingsCount { get; init; }
    public int CanceledBookingsCount { get; init; }
}
