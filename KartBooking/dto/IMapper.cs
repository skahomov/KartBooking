using KartBooking.dto.response;
using KartBooking.model;

namespace KartBooking.dto;

/// <summary>
/// Контракт маппера доменных моделей в DTO.
/// </summary>
public interface IMapper
{
    CustomerResponse Map(Customer customer);
    TrackResponse Map(Track track);
    KartResponse Map(Kart kart);
    BookingResponse Map(Booking booking);
}