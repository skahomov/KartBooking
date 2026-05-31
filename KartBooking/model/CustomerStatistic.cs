namespace KartBooking.model;

/// <summary>
/// Статистика пользователя по бронированиям.
/// </summary>
public class CustomerStatistic
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public int ActiveBookingsCount { get; set; }
    public int CanceledBookingsCount { get; set; }

    public Customer Customer { get; set; } = null!;
}