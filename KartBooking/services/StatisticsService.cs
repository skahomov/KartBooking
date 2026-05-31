using KartBooking.database;
using KartBooking.dto.response;
using KartBooking.interfaces;
using KartBooking.model;
using Microsoft.EntityFrameworkCore;

namespace KartBooking.services;

public class StatisticsService(KartingDbContext db) : IStatisticsService
{
    public async Task<CustomerStatisticsResponse> GetCustomerStatisticsAsync(Guid customerId)
    {
        var customer = await db.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == customerId);
        if (customer is null)
            throw new InvalidOperationException($"Customer {customerId} not found.");

        var stats = await db.CustomerStatistics
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CustomerId == customerId);

        return new CustomerStatisticsResponse
        {
            FullName = customer.FullName,
            ActiveBookingsCount = stats?.ActiveBookingsCount ?? 0,
            CanceledBookingsCount = stats?.CanceledBookingsCount ?? 0
        };
    }

    public async Task<IReadOnlyList<TopRacerResponse>> GetTopActiveRacersAsync(int top)
    {
        var query = from cs in db.CustomerStatistics
                    join c in db.Customers on cs.CustomerId equals c.Id
                    orderby cs.ActiveBookingsCount descending, cs.CanceledBookingsCount ascending
                    select new TopRacerResponse
                    {
                        FullName = c.FullName,
                        ActiveBookingsCount = cs.ActiveBookingsCount
                    };

        return await query.Take(top).ToListAsync();
    }

    public async Task OnBookingCreatedAsync(Guid customerId)
    {
        var stats = await db.CustomerStatistics
            .FirstOrDefaultAsync(c => c.CustomerId == customerId);
        if (stats is null)
        {
            stats = new CustomerStatistic
            {
                Id = Guid.NewGuid(),
                CustomerId = customerId,
                ActiveBookingsCount = 0,
                CanceledBookingsCount = 0
            };
            db.CustomerStatistics.Add(stats);
        }
        stats.ActiveBookingsCount++;
        await db.SaveChangesAsync();
    }

    public async Task OnBookingCanceledAsync(Guid customerId)
    {
        var stats = await db.CustomerStatistics
            .FirstOrDefaultAsync(c => c.CustomerId == customerId);
        if (stats is null)
        {
            stats = new CustomerStatistic
            {
                Id = Guid.NewGuid(),
                CustomerId = customerId,
                ActiveBookingsCount = 0,
                CanceledBookingsCount = 0
            };
            db.CustomerStatistics.Add(stats);
        }
        
        if (stats.ActiveBookingsCount > 0)
            stats.ActiveBookingsCount--;
        stats.CanceledBookingsCount++;
        await db.SaveChangesAsync();
    }

    public async Task OnBookingDeletedAsync(Booking booking)
    {
        var stats = await db.CustomerStatistics
            .FirstOrDefaultAsync(c => c.CustomerId == booking.CustomerId);
        if (stats is null) return;

        if (booking.Status == BookingStatus.Booked && stats.ActiveBookingsCount > 0)
            stats.ActiveBookingsCount--;
        else if (booking.Status == BookingStatus.Canceled && stats.CanceledBookingsCount > 0)
            stats.CanceledBookingsCount--;

        await db.SaveChangesAsync();
    }
}