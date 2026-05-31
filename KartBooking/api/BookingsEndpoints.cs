using KartBooking.dto;
using KartBooking.dto.request;
using KartBooking.dto.response;
using KartBooking.interfaces;
using KartBooking.model;

namespace KartBooking.api;

public static class BookingsEndpoints
{
    public static RouteGroupBuilder MapBookingsEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/bookings").WithTags("Bookings");

        // GET /api/bookings?page=1&size=20&trackId=...&date=...&timeSlot=...
        group.MapGet("/", async (IBookingService service, IMapper mapper,
                int page = 1, int size = 20, Guid? trackId = null, DateOnly? date = null, TimeOnly? timeSlot = null) =>
            {
                if (page < 1) page = 1;
                if (size < 1) size = 20;
                var paged = await service.GetAllAsync(page, size, trackId, date, timeSlot);
                var response = new PagedResponse<BookingResponse>
                {
                    Items = paged.Items.Select(mapper.Map),
                    PageNumber = paged.PageNumber,
                    PageSize = paged.PageSize,
                    TotalCount = paged.TotalCount,
                    TotalPages = paged.TotalPages
                };
                return Results.Ok(response);
            })
            .WithSummary("Получить список бронирований с фильтрацией и пагинацией")
            .Produces<PagedResponse<BookingResponse>>(StatusCodes.Status200OK);
        
        // GET /api/bookings/{id}
        group.MapGet("/{id:guid}", async (Guid id, IBookingService service, IMapper mapper) =>
            {
                var booking = await service.GetByIdAsync(id);
                return booking is null
                    ? Results.NotFound(new ErrorResponse { Message = "Бронирование не найдено." })
                    : Results.Ok(mapper.Map(booking));
            })
            .WithSummary("Получить бронирование по ID")
            .Produces<BookingResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        // POST /api/bookings
        group.MapPost("/", async (CreateBookingRequest request, IBookingService service, IMapper mapper) =>
            {
                try
                {
                    var created = await service.CreateAsync(request);
                    return Results.Created($"/api/bookings/{created.Id}", mapper.Map(created));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Создать бронирование")
            .Produces<BookingResponse>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        // PUT /api/bookings/{id}
        group.MapPut("/{id:guid}", async (Guid id, UpdateBookingRequest request, IBookingService service, IMapper mapper) =>
            {
                try
                {
                    var updated = await service.UpdateAsync(id, request);
                    return updated is null
                        ? Results.NotFound(new ErrorResponse { Message = "Бронирование не найдено." })
                        : Results.Ok(mapper.Map(updated));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Полностью обновить бронирование")
            .Produces<BookingResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        // PATCH /api/bookings/{id}
        group.MapPatch("/{id:guid}", async (Guid id, PatchBookingRequest request, IBookingService service, IMapper mapper) =>
            {
                try
                {
                    var updated = await service.PatchAsync(id, request);
                    return updated is null
                        ? Results.NotFound(new ErrorResponse { Message = "Бронирование не найдено." })
                        : Results.Ok(mapper.Map(updated));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Частично обновить бронирование")
            .Produces<BookingResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        // PATCH /api/bookings/cancel/{id}
        group.MapPatch("/cancel/{id:guid}", async (Guid id, IBookingService service, IMapper mapper) =>
            {
                try
                {
                    var canceled = await service.CancelAsync(id);
                    return canceled is null
                        ? Results.NotFound(new ErrorResponse { Message = "Бронирование не найдено." })
                        : Results.Ok(mapper.Map(canceled));
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Отменить бронирование")
            .Produces<BookingResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        // DELETE /api/bookings/{id}
        group.MapDelete("/{id:guid}", async (Guid id, IBookingService service) =>
            {
                var deleted = await service.DeleteAsync(id);
                return deleted
                    ? Results.NoContent()
                    : Results.NotFound(new ErrorResponse { Message = "Бронирование не найдено." });
            })
            .WithSummary("Удалить бронирование")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        // --- Поиски с пагинацией ---
        group.MapGet("/search/by-customer/{customerId:guid}", async (
                Guid customerId, IBookingService service, IMapper mapper, int page = 1, int size = 20) =>
            {
                if (page < 1) page = 1;
                if (size < 1) size = 20;
                var paged = await service.SearchByCustomerAsync(customerId, page, size);
                var response = new PagedResponse<BookingResponse>
                {
                    Items = paged.Items.Select(mapper.Map),
                    PageNumber = paged.PageNumber,
                    PageSize = paged.PageSize,
                    TotalCount = paged.TotalCount,
                    TotalPages = paged.TotalPages
                };
                return Results.Ok(response);
            })
            .WithSummary("Найти бронирования по клиенту с пагинацией")
            .Produces<PagedResponse<BookingResponse>>(StatusCodes.Status200OK);

        group.MapGet("/search/by-track/{trackId:guid}", async (
                Guid trackId, IBookingService service, IMapper mapper, int page = 1, int size = 20) =>
            {
                if (page < 1) page = 1;
                if (size < 1) size = 20;
                var paged = await service.SearchByTrackAsync(trackId, page, size);
                var response = new PagedResponse<BookingResponse>
                {
                    Items = paged.Items.Select(mapper.Map),
                    PageNumber = paged.PageNumber,
                    PageSize = paged.PageSize,
                    TotalCount = paged.TotalCount,
                    TotalPages = paged.TotalPages
                };
                return Results.Ok(response);
            })
            .WithSummary("Найти бронирования по треку с пагинацией")
            .Produces<PagedResponse<BookingResponse>>(StatusCodes.Status200OK);

        group.MapGet("/search/by-date/{date}", async (
                DateOnly date, IBookingService service, IMapper mapper, int page = 1, int size = 20) =>
            {
                if (page < 1) page = 1;
                if (size < 1) size = 20;
                var paged = await service.SearchByDateAsync(date, page, size);
                var response = new PagedResponse<BookingResponse>
                {
                    Items = paged.Items.Select(mapper.Map),
                    PageNumber = paged.PageNumber,
                    PageSize = paged.PageSize,
                    TotalCount = paged.TotalCount,
                    TotalPages = paged.TotalPages
                };
                return Results.Ok(response);
            })
            .WithSummary("Найти бронирования по дате с пагинацией")
            .Produces<PagedResponse<BookingResponse>>(StatusCodes.Status200OK);

        group.MapGet("/search/by-status/{status}", async (
                BookingStatus status, IBookingService service, IMapper mapper, int page = 1, int size = 20) =>
            {
                if (page < 1) page = 1;
                if (size < 1) size = 20;
                var paged = await service.SearchByStatusAsync(status, page, size);
                var response = new PagedResponse<BookingResponse>
                {
                    Items = paged.Items.Select(mapper.Map),
                    PageNumber = paged.PageNumber,
                    PageSize = paged.PageSize,
                    TotalCount = paged.TotalCount,
                    TotalPages = paged.TotalPages
                };
                return Results.Ok(response);
            })
            .WithSummary("Найти бронирования по статусу с пагинацией")
            .Produces<PagedResponse<BookingResponse>>(StatusCodes.Status200OK);

        return api;
    }
}