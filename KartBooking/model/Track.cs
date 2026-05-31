namespace KartBooking.model;

/// <summary>
/// Трек (трасса) для картинга.
/// </summary>
public class Track
{
    /// <summary>
    /// Уникальный идентификатор трека.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Название трека.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Описание трека.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Город расположения.
    /// </summary>
    public string Town { get; set; } = string.Empty;

    /// <summary>
    /// Длина трека в метрах.
    /// </summary>
    public int Length { get; set; }
}