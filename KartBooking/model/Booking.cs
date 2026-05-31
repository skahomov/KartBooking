namespace KartBooking.model;

/// <summary>
/// Бронирование сеанса картинга.
/// </summary>
public class Booking
{
    /// <summary>
    /// Уникальный идентификатор бронирования.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Идентификатор клиента.
    /// </summary>
    public Guid CustomerId { get; set; }

    /// <summary>
    /// Идентификатор трека.
    /// </summary>
    public Guid TrackId { get; set; }

    /// <summary>
    /// Идентификатор карта.
    /// </summary>
    public Guid KartId { get; set; }

    /// <summary>
    /// Дата бронирования.
    /// </summary>
    public DateOnly Date { get; set; }

    /// <summary>
    /// Временной слот (начало сеанса).
    /// </summary>
    public TimeOnly TimeSlot { get; set; }

    /// <summary>
    /// Текущий статус бронирования.
    /// </summary>
    public BookingStatus Status { get; set; }

    /// <summary>
    /// Момент создания записи (UTC).
    /// </summary>
    public DateTime CreatedAtUtc { get; set; }

    /// <summary>
    /// Момент последнего обновления (UTC).
    /// </summary>
    public DateTime UpdatedAtUtc { get; set; }
}