namespace KartBooking.model;

/// <summary>
/// Клиент, осуществляющий бронирование.
/// </summary>
public class Customer
{
    /// <summary>
    /// Уникальный идентификатор клиента.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Имя клиента.
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Фамилия клиента.
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Полное имя (FirstName + LastName).
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Адрес электронной почты.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Дата рождения.
    /// </summary>
    public DateOnly BirthDate { get; set; }
}