using KartBooking.dto.response;
using KartBooking.model;

namespace KartBooking.interfaces;

public interface IStatisticsService
{
    /// <summary>Получить статистику пользователя по ID</summary>
    Task<CustomerStatisticsResponse> GetCustomerStatisticsAsync(Guid customerId);
    
    /// <summary>Получить топ N активных гонщиков (по убыванию активных броней, при равных — по возрастанию отменённых)</summary>
    Task<IReadOnlyList<TopRacerResponse>> GetTopActiveRacersAsync(int top);
    
    // Методы для обновления статистики при событиях
    Task OnBookingCreatedAsync(Guid customerId);
    Task OnBookingCanceledAsync(Guid customerId);
    Task OnBookingDeletedAsync(Booking booking);
}