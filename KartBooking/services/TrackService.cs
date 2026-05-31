using KartBooking.database;
using KartBooking.dto.request;
using KartBooking.dto.response;
using KartBooking.interfaces;
using KartBooking.model;
using Microsoft.EntityFrameworkCore;

namespace KartBooking.services;

public class TrackService(KartingDbContext db) : ITrackService
{
    public async Task<PagedResponse<Track>> GetAllAsync(int pageNumber, int pageSize)
    {
        var query = db.Tracks.AsNoTracking().OrderBy(t => t.Name);
        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResponse<Track>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };
    }

    public async Task<Track?> GetByIdAsync(Guid id)
        => await db.Tracks.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);

    public async Task<IReadOnlyList<Kart>> GetKartsByTrackIdAsync(Guid trackId)
        => await db.Karts.AsNoTracking().Where(k => k.TrackId == trackId).OrderBy(k => k.KartNum).ToListAsync();

    public async Task<Track> AddAsync(CreateTrackRequest request)
    {
        var id = request.Id ?? Guid.NewGuid();
        if (await db.Tracks.AnyAsync(t => t.Id == id))
            throw new InvalidOperationException($"Track {id} already exists.");

        var track = new Track
        {
            Id = id,
            Name = request.Name,
            Description = request.Description,
            Town =  request.Town,
            Length =  request.Length
        };
        db.Tracks.Add(track);
        await db.SaveChangesAsync();
        return track;
    }
    
    public async Task<Track?> UpdateAsync(Guid id, UpdateTrackRequest request)
    {
        var track = await db.Tracks.FirstOrDefaultAsync(t => t.Id == id);
        if (track is null) return null;

        track.Name = request.Name;
        track.Description = request.Description;
        track.Town = request.Town;
        track.Length = request.Length;
        await db.SaveChangesAsync();
        return track;
    }

    public async Task<Track?> PatchAsync(Guid id, PatchTrackRequest request)
    {
        var track = await db.Tracks.FirstOrDefaultAsync(t => t.Id == id);
        if (track is null) return null;

        if (!string.IsNullOrWhiteSpace(request.Name))
            track.Name = request.Name;
        if (!string.IsNullOrWhiteSpace(request.Description))
            track.Description = request.Description;
        if (!string.IsNullOrWhiteSpace(request.Town))
            track.Town = request.Town;
        if (request.Length.HasValue)
            track.Length = request.Length.Value;

        await db.SaveChangesAsync();
        return track;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var track = await db.Tracks.FirstOrDefaultAsync(t => t.Id == id);
        if (track is null) return false;

        var hasKarts = await db.Karts.AnyAsync(k => k.Id == id);
        if (hasKarts)
            throw new InvalidOperationException("Cannot delete track with existing karts.");
        
        db.Tracks.Remove(track);
        await db.SaveChangesAsync();
        return true;
    }
}
