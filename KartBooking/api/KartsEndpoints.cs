using KartBooking.dto;
using KartBooking.dto.request;
using KartBooking.dto.response;
using KartBooking.interfaces;

namespace KartBooking.api;

public static class KartsEndpoints
{
    public static RouteGroupBuilder MapKartsEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/karts").WithTags("Karts");

        // GET /api/karts?page=1&size=20
        group.MapGet("/", async (IKartService service, IMapper mapper, int page = 1, int size = 20) =>
            {
                if (page < 1) page = 1;
                if (size < 1) size = 20;
                var paged = await service.GetAllAsync(page, size);
                var response = new PagedResponse<KartResponse>
                {
                    Items = paged.Items.Select(mapper.Map),
                    PageNumber = paged.PageNumber,
                    PageSize = paged.PageSize,
                    TotalCount = paged.TotalCount,
                    TotalPages = paged.TotalPages
                };
                return Results.Ok(response);
            })
            .WithSummary("Получить список картов с пагинацией")
            .Produces<PagedResponse<KartResponse>>(StatusCodes.Status200OK);

        // GET /api/karts/{id}
        group.MapGet("/{id:guid}", async (Guid id, IKartService service, IMapper mapper) =>
            {
                var kart = await service.GetByIdAsync(id);
                return kart is null
                    ? Results.NotFound(new ErrorResponse { Message = "Карт не найден." })
                    : Results.Ok(mapper.Map(kart));
            })
            .WithSummary("Получить карт по ID")
            .Produces<KartResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        // POST /api/karts
        group.MapPost("/", async (CreateKartRequest request, IKartService service, IMapper mapper) =>
            {
                try
                {
                    var created = await service.AddAsync(request);
                    return Results.Created($"/api/karts/{created.Id}", mapper.Map(created));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Создать карт")
            .Produces<KartResponse>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        // PUT /api/karts/{id}
        group.MapPut("/{id:guid}", async (Guid id, UpdateKartRequest request, IKartService service, IMapper mapper) =>
            {
                try
                {
                    var updated = await service.UpdateAsync(id, request);
                    return updated is null
                        ? Results.NotFound(new ErrorResponse { Message = "Карт не найден." })
                        : Results.Ok(mapper.Map(updated));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Полностью обновить карт")
            .Produces<KartResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        // PATCH /api/karts/{id}
        group.MapPatch("/{id:guid}", async (Guid id, PatchKartRequest request, IKartService service, IMapper mapper) =>
            {
                try
                {
                    var updated = await service.PatchAsync(id, request);
                    return updated is null
                        ? Results.NotFound(new ErrorResponse { Message = "Карт не найден." })
                        : Results.Ok(mapper.Map(updated));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Частично обновить карт")
            .Produces<KartResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        // DELETE /api/karts/{id}
        group.MapDelete("/{id:guid}", async (Guid id, IKartService service) =>
            {
                try
                {
                    var deleted = await service.DeleteAsync(id);
                    return deleted
                        ? Results.NoContent()
                        : Results.NotFound(new ErrorResponse { Message = "Карт не найден." });
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Удалить карт")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}