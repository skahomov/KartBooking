using KartBooking.database;
using KartBooking.dto.request;
using KartBooking.dto.response;
using KartBooking.interfaces;
using KartBooking.model;
using Microsoft.EntityFrameworkCore;

namespace KartBooking.services;

public class BookingService(KartingDbContext db, IStatisticsService statisticsService) : IBookingService
{
    // Валидация временного слота (минуты 00,15,30,45)
    private static readonly HashSet<int> AllowedMinutes = [0, 15, 30, 45];

    private static void ValidateTimeSlot(TimeOnly timeSlot)
    {
        if (!AllowedMinutes.Contains(timeSlot.Minute))
            throw new ArgumentException("TimeSlot must have minutes 00, 15, 30, or 45.");
    }

    private async Task ValidateEntitiesExistAsync(Guid customerId, Guid trackId, Guid kartId)
    {
        if (!await db.Customers.AnyAsync(c => c.Id == customerId))
            throw new InvalidOperationException($"Customer {customerId} not found.");
        if (!await db.Tracks.AnyAsync(t => t.Id == trackId))
            throw new InvalidOperationException($"Track {trackId} not found.");
        var kart = await db.Karts.FirstOrDefaultAsync(k => k.Id == kartId);
        if (kart is null)
            throw new InvalidOperationException($"Kart {kartId} not found.");
        if (kart.TrackId != trackId)
            throw new InvalidOperationException($"Kart {kartId} does not belong to track {trackId}.");
    }

    private async Task<bool> IsSlotOccupiedAsync(Guid? excludeBookingId, Guid trackId, Guid kartId, DateOnly date, TimeOnly timeSlot)
    {
        var query = db.Bookings.Where(b =>
            b.TrackId == trackId &&
            b.KartId == kartId &&
            b.Date == date &&
            b.TimeSlot == timeSlot &&
            b.Status == BookingStatus.Booked);
        if (excludeBookingId.HasValue)
            query = query.Where(b => b.Id != excludeBookingId.Value);
        return await query.AnyAsync();
    }
    
    private static void EnsureNotCanceled(Booking booking)
    {
        if (booking.Status == BookingStatus.Canceled)
            throw new InvalidOperationException("Нельзя изменять отменённое бронирование.");
    }

    public async Task<PagedResponse<Booking>> GetAllAsync(
        int pageNumber, int pageSize,
        Guid? trackId = null, DateOnly? date = null, TimeOnly? timeSlot = null)
    {
        var query = db.Bookings
            .AsNoTracking()
            .OrderBy(b => b.Date)
            .ThenBy(b => b.TimeSlot)
            .AsQueryable();

        if (trackId.HasValue)
            query = query.Where(b => b.TrackId == trackId.Value);
        if (date.HasValue)
            query = query.Where(b => b.Date == date.Value);
        if (timeSlot.HasValue)
            query = query.Where(b => b.TimeSlot == timeSlot.Value);

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResponse<Booking>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };
    }

    public async Task<Booking?> GetByIdAsync(Guid id)
        => await db.Bookings.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);

    public async Task<Booking> CreateAsync(CreateBookingRequest request)
    {
        ValidateTimeSlot(request.TimeSlot);
        await ValidateEntitiesExistAsync(request.CustomerId, request.TrackId, request.KartId);

        if (await IsSlotOccupiedAsync(null, request.TrackId, request.KartId, request.Date, request.TimeSlot))
            throw new InvalidOperationException("Time slot already booked.");

        var booking = new Booking
        {
            Id = request.Id ?? Guid.NewGuid(),
            CustomerId = request.CustomerId,
            TrackId = request.TrackId,
            KartId = request.KartId,
            Date = request.Date,
            TimeSlot = request.TimeSlot,
            Status = BookingStatus.Booked,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };
        db.Bookings.Add(booking);
        await db.SaveChangesAsync();
        await statisticsService.OnBookingCreatedAsync(booking.CustomerId);
        return booking;
    }

    public async Task<Booking?> UpdateAsync(Guid id, UpdateBookingRequest request)
    {
        ValidateTimeSlot(request.TimeSlot);
        var booking = await db.Bookings.FirstOrDefaultAsync(b => b.Id == id);
        if (booking is null) return null;
        
        EnsureNotCanceled(booking);

        await ValidateEntitiesExistAsync(request.CustomerId, request.TrackId, request.KartId);

        if (await IsSlotOccupiedAsync(id, request.TrackId, request.KartId, request.Date, request.TimeSlot))
            throw new InvalidOperationException("Time slot already booked.");

        booking.CustomerId = request.CustomerId;
        booking.TrackId = request.TrackId;
        booking.KartId = request.KartId;
        booking.Date = request.Date;
        booking.TimeSlot = request.TimeSlot;
        booking.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return booking;
    }

    public async Task<Booking?> PatchAsync(Guid id, PatchBookingRequest request)
    {
        var booking = await db.Bookings.FirstOrDefaultAsync(b => b.Id == id);
        if (booking is null) return null;
        
        EnsureNotCanceled(booking);

        // Подготовка новых значений
        var newCustomerId = request.CustomerId ?? booking.CustomerId;
        var newTrackId = request.TrackId ?? booking.TrackId;
        var newKartId = request.KartId ?? booking.KartId;
        var newDate = request.Date ?? booking.Date;
        var newTimeSlot = request.TimeSlot ?? booking.TimeSlot;

        if (request.TimeSlot.HasValue)
            ValidateTimeSlot(newTimeSlot);

        // Проверка существования связанных сущностей, если изменились
        if (request.CustomerId.HasValue || request.TrackId.HasValue || request.KartId.HasValue)
            await ValidateEntitiesExistAsync(newCustomerId, newTrackId, newKartId);

        // Проверка уникальности, если изменились ключевые поля
        if (request.TrackId.HasValue || request.KartId.HasValue || request.Date.HasValue || request.TimeSlot.HasValue)
        {
            if (await IsSlotOccupiedAsync(id, newTrackId, newKartId, newDate, newTimeSlot))
                throw new InvalidOperationException("Time slot already booked.");
        }

        booking.CustomerId = newCustomerId;
        booking.TrackId = newTrackId;
        booking.KartId = newKartId;
        booking.Date = newDate;
        booking.TimeSlot = newTimeSlot;
        booking.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return booking;
    }

    public async Task<Booking?> CancelAsync(Guid id)
    {
        var booking = await db.Bookings.FirstOrDefaultAsync(b => b.Id == id);
        if (booking is null) return null;
        if (booking.Status == BookingStatus.Canceled)
            throw new InvalidOperationException("Бронирование уже отменено.");

        booking.Status = BookingStatus.Canceled;
        booking.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();
        await statisticsService.OnBookingCanceledAsync(booking.CustomerId);
        return booking;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var booking = await db.Bookings.FirstOrDefaultAsync(b => b.Id == id);
        if (booking is null) return false;
    
        var customerId = booking.CustomerId;
        var status = booking.Status;
    
        db.Bookings.Remove(booking);
        await db.SaveChangesAsync();
    
        if (status == BookingStatus.Booked)
        {
            var stats = await db.CustomerStatistics.FirstOrDefaultAsync(us => us.CustomerId == customerId);
            if (stats != null && stats.ActiveBookingsCount > 0)
                stats.ActiveBookingsCount--;
        }
        else if (status == BookingStatus.Canceled)
        {
            var stats = await db.CustomerStatistics.FirstOrDefaultAsync(us => us.CustomerId == customerId);
            if (stats != null && stats.CanceledBookingsCount > 0)
                stats.CanceledBookingsCount--;
        }
        await db.SaveChangesAsync();
    
        return true;
    }

    // Поиски
    public async Task<PagedResponse<Booking>> SearchByCustomerAsync(Guid customerId, int pageNumber, int pageSize)
    {
        var query = db.Bookings
            .AsNoTracking()
            .Where(b => b.CustomerId == customerId)
            .OrderBy(b => b.Date)
            .ThenBy(b => b.TimeSlot);

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResponse<Booking>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };
    }

    public async Task<PagedResponse<Booking>> SearchByTrackAsync(Guid trackId, int pageNumber, int pageSize)
    {
        var query = db.Bookings
            .AsNoTracking()
            .Where(b => b.TrackId == trackId)
            .OrderBy(b => b.Date)
            .ThenBy(b => b.TimeSlot);

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResponse<Booking>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };
    }

    public async Task<PagedResponse<Booking>> SearchByDateAsync(DateOnly date, int pageNumber, int pageSize)
    {
        var query = db.Bookings
            .AsNoTracking()
            .Where(b => b.Date == date)
            .OrderBy(b => b.Date)
            .ThenBy(b => b.TimeSlot);

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResponse<Booking>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };
    }

    public async Task<PagedResponse<Booking>> SearchByStatusAsync(BookingStatus status, int pageNumber, int pageSize)
    {
        var query = db.Bookings
            .AsNoTracking()
            .Where(b => b.Status == status)
            .OrderBy(b => b.Date)
            .ThenBy(b => b.TimeSlot);

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResponse<Booking>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };
    }
}
