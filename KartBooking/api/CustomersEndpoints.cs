using KartBooking.dto;
using KartBooking.dto.request;
using KartBooking.dto.response;
using KartBooking.interfaces;

namespace KartBooking.api;

public static class CustomersEndpoints
{
    public static RouteGroupBuilder MapCustomersEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/customers").WithTags("Customers");

        // GET /api/customers?page=1&size=20
        group.MapGet("/", async (ICustomerService service, IMapper mapper, int page = 1, int size = 20) =>
            {
                if (page < 1) page = 1;
                if (size < 1) size = 20;
                var paged = await service.GetAllAsync(page, size);
                var response = new PagedResponse<CustomerResponse>
                {
                    Items = paged.Items.Select(mapper.Map),
                    PageNumber = paged.PageNumber,
                    PageSize = paged.PageSize,
                    TotalCount = paged.TotalCount,
                    TotalPages = paged.TotalPages
                };
                return Results.Ok(response);
            })
            .WithSummary("Получить список клиентов с пагинацией")
            .Produces<PagedResponse<CustomerResponse>>(StatusCodes.Status200OK);

        // GET /api/customers/{id}
        group.MapGet("/{id:guid}", async (Guid id, ICustomerService service, IMapper mapper) =>
            {
                var customer = await service.GetByIdAsync(id);
                return customer is null
                    ? Results.NotFound(new ErrorResponse { Message = "Клиент не найден." })
                    : Results.Ok(mapper.Map(customer));
            })
            .WithSummary("Получить клиента по ID")
            .Produces<CustomerResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        // POST /api/customers
        group.MapPost("/", async (CreateCustomerRequest request, ICustomerService service, IMapper mapper) =>
            {
                try
                {
                    var created = await service.AddAsync(request);
                    return Results.Created($"/api/customers/{created.Id}", mapper.Map(created));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Создать клиента")
            .Produces<CustomerResponse>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        // PUT /api/customers/{id}
        group.MapPut("/{id:guid}", async (Guid id, UpdateCustomerRequest request, ICustomerService service, IMapper mapper) =>
            {
                try
                {
                    var updated = await service.UpdateAsync(id, request);
                    return updated is null
                        ? Results.NotFound(new ErrorResponse { Message = "Клиент не найден." })
                        : Results.Ok(mapper.Map(updated));
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Полностью обновить клиента")
            .Produces<CustomerResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        // PATCH /api/customers/{id}
        group.MapPatch("/{id:guid}", async (Guid id, PatchCustomerRequest request, ICustomerService service, IMapper mapper) =>
            {
                var updated = await service.PatchAsync(id, request);
                return updated is null
                    ? Results.NotFound(new ErrorResponse { Message = "Клиент не найден." })
                    : Results.Ok(mapper.Map(updated));
            })
            .WithSummary("Частично обновить клиента")
            .Produces<CustomerResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        // DELETE /api/customers/{id}
        group.MapDelete("/{id:guid}", async (Guid id, ICustomerService service) =>
            {
                try
                {
                    var deleted = await service.DeleteAsync(id);
                    return deleted
                        ? Results.NoContent()
                        : Results.NotFound(new ErrorResponse { Message = "Клиент не найден." });
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Удалить клиента")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}