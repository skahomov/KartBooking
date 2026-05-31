using KartBooking.database;
using KartBooking.dto.request;
using KartBooking.dto.response;
using KartBooking.interfaces;
using KartBooking.model;
using Microsoft.EntityFrameworkCore;

namespace KartBooking.services;

public class CustomerService(KartingDbContext db) : ICustomerService
{
    public async Task<PagedResponse<Customer>> GetAllAsync(int pageNumber, int pageSize)
    {
        var query = db.Customers.AsNoTracking().OrderBy(c => c.FullName);
        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResponse<Customer>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };
    }


    public async Task<Customer?> GetByIdAsync(Guid id)
        => await db.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);

    public async Task<Customer> AddAsync(CreateCustomerRequest request)
    {
        ValidateCustomer(request);
        var id = request.Id ?? Guid.NewGuid();
        if (await db.Customers.AnyAsync(c => c.Id == id))
            throw new InvalidOperationException($"Customer {id} already exists.");

        var fullName = $"{request.FirstName.Trim()} {request.LastName.Trim()}";
        var customer = new Customer
        {
            Id = id,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            FullName = fullName,
            Email = request.Email.Trim().ToLower(),
            BirthDate = request.BirthDate
        };
        db.Customers.Add(customer);
        await db.SaveChangesAsync();
        return customer;
    }


    public async Task<Customer?> UpdateAsync(Guid id, UpdateCustomerRequest request)
    {
        ValidateCustomer(request);
        var customer = await db.Customers.FirstOrDefaultAsync(c => c.Id == id);
        if (customer is null) return null;

        customer.FirstName = request.FirstName.Trim();
        customer.LastName = request.LastName.Trim();
        customer.FullName = $"{request.FirstName.Trim()} {request.LastName.Trim()}";
        customer.Email = request.Email.Trim().ToLower();
        customer.BirthDate = request.BirthDate;
        await db.SaveChangesAsync();
        return customer;
    }

    public async Task<Customer?> PatchAsync(Guid id, PatchCustomerRequest request)
    {
        var customer = await db.Customers.FirstOrDefaultAsync(c => c.Id == id);
        if (customer is null) return null;

        if (!string.IsNullOrWhiteSpace(request.FirstName))
            customer.FirstName = request.FirstName.Trim();
        if (!string.IsNullOrWhiteSpace(request.LastName))
            customer.LastName = request.LastName.Trim();
        
        // Если изменилось имя или фамилия, обновляем FullName
        if (request.FirstName != null || request.LastName != null)
            customer.FullName = $"{customer.FirstName} {customer.LastName}";
        
        if (!string.IsNullOrWhiteSpace(request.Email))
            customer.Email = request.Email.Trim().ToLower();
        if (request.BirthDate.HasValue)
            customer.BirthDate = request.BirthDate.Value;

        await db.SaveChangesAsync();
        return customer;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var customer = await db.Customers.FirstOrDefaultAsync(c => c.Id == id);
        if (customer is null) return false;

        var hasBookings = await db.Bookings.AnyAsync(b => b.CustomerId == id);
        if (hasBookings)
            throw new InvalidOperationException("Cannot delete customer with existing bookings.");

        db.Customers.Remove(customer);
        await db.SaveChangesAsync();
        return true;
    }

    private static void ValidateCustomer(dynamic request)
    {
        if (string.IsNullOrWhiteSpace(request.FirstName))
            throw new ArgumentException("First name is required.");
        if (string.IsNullOrWhiteSpace(request.LastName))
            throw new ArgumentException("Last name is required.");
        if (string.IsNullOrWhiteSpace(request.Email))
            throw new ArgumentException("Email is required.");
    }
}
