using KartBooking.dto.request;
using KartBooking.dto.response;
using KartBooking.model;

namespace KartBooking.interfaces;

public interface ITrackService
{
    Task<PagedResponse<Track>> GetAllAsync(int pageNumber, int pageSize);
    Task<Track?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<Kart>> GetKartsByTrackIdAsync(Guid trackId);
    Task<Track> AddAsync(CreateTrackRequest request);
    Task<Track?> UpdateAsync(Guid id, UpdateTrackRequest request);
    Task<Track?> PatchAsync(Guid id, PatchTrackRequest request);
    Task<bool> DeleteAsync(Guid id);
}
