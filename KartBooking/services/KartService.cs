using KartBooking.database;
using KartBooking.dto.request;
using KartBooking.dto.response;
using KartBooking.interfaces;
using KartBooking.model;
using Microsoft.EntityFrameworkCore;

namespace KartBooking.services;

public class KartService(KartingDbContext db) : IKartService
{
    public async Task<PagedResponse<Kart>> GetAllAsync(int pageNumber, int pageSize)
    {
        var query = db.Karts.AsNoTracking().OrderBy(k => k.KartNum);
        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResponse<Kart>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };
    }

    public async Task<Kart?> GetByIdAsync(Guid id)
        => await db.Karts.AsNoTracking().FirstOrDefaultAsync(k => k.Id == id);

    public async Task<Kart> AddAsync(CreateKartRequest request)
    {
        var id = request.Id ?? Guid.NewGuid();
        if (await db.Karts.AnyAsync(k => k.Id == id))
            throw new InvalidOperationException($"Kart with id {id} already exists");

        var kart = new Kart
        {
            Id = id,
            KartNum = request.KartNum,
            HorsePower = request.HorsePower,
            TrackId = request.TrackId
        };
        db.Karts.Add(kart);
        await db.SaveChangesAsync();
        return kart;
    }
    
    public async Task<Kart?> UpdateAsync(Guid id, UpdateKartRequest request)
    {
        var kart = await db.Karts.FirstOrDefaultAsync(k => k.Id == id);
        if (kart is null) return null;

        // Проверка существования трека
        if (!await db.Tracks.AnyAsync(t => t.Id == request.TrackId))
            throw new InvalidOperationException($"Track {request.TrackId} not found.");

        kart.KartNum = request.KartNum;
        kart.HorsePower = request.HorsePower;
        kart.TrackId = request.TrackId;
        await db.SaveChangesAsync();
        return kart;
    }

    public async Task<Kart?> PatchAsync(Guid id, PatchKartRequest request)
    {
        var kart = await db.Karts.FirstOrDefaultAsync(k => k.Id == id);
        if (kart is null) return null;

        if (request.KartNum.HasValue)
            kart.KartNum = request.KartNum.Value;
        if (request.HorsePower.HasValue)
            kart.HorsePower = request.HorsePower.Value;
        if (request.TrackId.HasValue)
        {
            if (!await db.Tracks.AnyAsync(t => t.Id == request.TrackId.Value))
                throw new InvalidOperationException($"Track {request.TrackId} not found.");
            kart.TrackId = request.TrackId.Value;
        }

        await db.SaveChangesAsync();
        return kart;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var kart = await db.Karts.FirstOrDefaultAsync(k => k.Id == id);
        if (kart is null) return false;
        
        db.Karts.Remove(kart);
        await db.SaveChangesAsync();
        return true;
    }
}
