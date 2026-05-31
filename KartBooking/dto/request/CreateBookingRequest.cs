namespace KartBooking.dto.request;

/// <summary>
/// Запрос на создание бронирования.
/// </summary>
public record CreateBookingRequest
{
    public Guid? Id { get; init; }
    public Guid CustomerId { get; init; }
    public Guid TrackId { get; init; }
    public Guid KartId { get; init; }
    public DateOnly Date { get; init; }
    public TimeOnly TimeSlot { get; init; }
}