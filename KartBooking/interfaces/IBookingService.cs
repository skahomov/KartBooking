using KartBooking.dto.request;
using KartBooking.dto.response;
using KartBooking.model;

namespace KartBooking.interfaces;

public interface IBookingService
{
    // Основной метод с опциональными фильтрами (trackId, date, timeSlot)
    Task<PagedResponse<Booking>> GetAllAsync(
        int pageNumber, int pageSize,
        Guid? trackId = null, DateOnly? date = null, TimeOnly? timeSlot = null);
    Task<Booking?> GetByIdAsync(Guid id);
    Task<Booking> CreateAsync(CreateBookingRequest request);
    Task<Booking?> UpdateAsync(Guid id, UpdateBookingRequest request);
    Task<Booking?> PatchAsync(Guid id, PatchBookingRequest request);
    Task<Booking?> CancelAsync(Guid id);
    Task<bool> DeleteAsync(Guid id);
    
    // Отдельные поиски
    Task<PagedResponse<Booking>> SearchByCustomerAsync(Guid customerId, int pageNumber, int pageSize);
    Task<PagedResponse<Booking>> SearchByTrackAsync(Guid trackId, int pageNumber, int pageSize);
    Task<PagedResponse<Booking>> SearchByDateAsync(DateOnly date, int pageNumber, int pageSize);
    Task<PagedResponse<Booking>> SearchByStatusAsync(BookingStatus status, int pageNumber, int pageSize);

}