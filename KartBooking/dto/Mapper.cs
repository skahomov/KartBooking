using KartBooking.dto.response;
using KartBooking.model;

namespace KartBooking.dto;

/// <summary>
/// Реализация маппинга.
/// </summary>
public class Mapper : IMapper
{
    public CustomerResponse Map(Customer customer) => new()
    {
        Id = customer.Id,
        FirstName = customer.FirstName,
        LastName = customer.LastName,
        FullName = customer.FullName,
        Email = customer.Email,
        BirthDate = customer.BirthDate
    };

    public TrackResponse Map(Track track) => new()
    {
        Id = track.Id,
        Name = track.Name,
        Description = track.Description,
        Town = track.Town,
        Length = track.Length
    };

    public KartResponse Map(Kart kart) => new()
    {
        Id = kart.Id,
        KartNum = kart.KartNum,
        HorsePower = kart.HorsePower,
        TrackId = kart.TrackId
    };

    public BookingResponse Map(Booking booking) => new()
    {
        Id = booking.Id,
        CustomerId = booking.CustomerId,
        TrackId = booking.TrackId,
        KartId = booking.KartId,
        Date = booking.Date,
        TimeSlot = booking.TimeSlot,
        Status = booking.Status,
        CreatedAtUtc = booking.CreatedAtUtc,
        UpdatedAtUtc = booking.UpdatedAtUtc
    };
}