using KartBooking.model;

namespace KartBooking.dto.request;

/// <summary>
/// Запрос на обновление брони (полная замена).
/// </summary>
public record UpdateBookingRequest
{
    public Guid CustomerId { get; init; }
    public Guid TrackId { get; init; }
    public Guid KartId { get; init; }
    public DateOnly Date { get; init; }
    public TimeOnly TimeSlot { get; init; }
}