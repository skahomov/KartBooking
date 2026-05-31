namespace KartBooking.model;

/// <summary>
/// Карт, доступный для бронирования на определённом треке.
/// </summary>
public class Kart
{
    /// <summary>
    /// Уникальный идентификатор карта.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Номер карта (для отображения).
    /// </summary>
    public int KartNum { get; set; }

    /// <summary>
    /// Мощность в лошадиных силах.
    /// </summary>
    public int HorsePower { get; set; }

    /// <summary>
    /// Идентификатор трека, к которому привязан карт.
    /// </summary>
    public Guid TrackId { get; set; }
}