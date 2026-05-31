using KartBooking.dto.request;
using KartBooking.dto.response;
using KartBooking.model;

namespace KartBooking.interfaces;

public interface IKartService
{
    Task<PagedResponse<Kart>> GetAllAsync(int pageNumber, int pageSize);
    Task<Kart?> GetByIdAsync(Guid id);
    Task<Kart> AddAsync(CreateKartRequest request);
    Task<Kart?> UpdateAsync(Guid id, UpdateKartRequest request);
    Task<Kart?> PatchAsync(Guid id, PatchKartRequest request);
    Task<bool> DeleteAsync(Guid id);
}