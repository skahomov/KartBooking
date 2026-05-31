using KartBooking.model;

namespace KartBooking.dto.response;

/// <summary>
/// Ответ с данными бронирования.
/// </summary>
public record BookingResponse
{
    public Guid Id { get; init; }
    public Guid CustomerId { get; init; }
    public Guid TrackId { get; init; }
    public Guid KartId { get; init; }
    public DateOnly Date { get; init; }
    public TimeOnly TimeSlot { get; init; }
    public BookingStatus Status { get; init; }
    public DateTime CreatedAtUtc { get; init; }
    public DateTime UpdatedAtUtc { get; init; }
}