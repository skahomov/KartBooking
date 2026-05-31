using KartBooking.dto.request;
using KartBooking.dto.response;
using KartBooking.model;

namespace KartBooking.interfaces;

public interface ICustomerService
{
    Task<PagedResponse<Customer>> GetAllAsync(int pageNumber, int pageSize);
    Task<Customer?> GetByIdAsync(Guid id);
    Task<Customer> AddAsync(CreateCustomerRequest request);
    Task<Customer?> UpdateAsync(Guid id, UpdateCustomerRequest request);
    Task<Customer?> PatchAsync(Guid id, PatchCustomerRequest request);
    Task<bool> DeleteAsync(Guid id);
}
