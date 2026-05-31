using KartBooking.dto;
using KartBooking.dto.request;
using KartBooking.dto.response;
using KartBooking.interfaces;

namespace KartBooking.api;

public static class TracksEndpoints
{
    public static RouteGroupBuilder MapTracksEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/tracks").WithTags("Tracks");

        // GET /api/tracks?page=1&size=20
        group.MapGet("/", async (ITrackService service, IMapper mapper, int page = 1, int size = 20) =>
            {
                if (page < 1) page = 1;
                if (size < 1) size = 20;
                var paged = await service.GetAllAsync(page, size);
                var response = new PagedResponse<TrackResponse>
                {
                    Items = paged.Items.Select(mapper.Map),
                    PageNumber = paged.PageNumber,
                    PageSize = paged.PageSize,
                    TotalCount = paged.TotalCount,
                    TotalPages = paged.TotalPages
                };
                return Results.Ok(response);
            })
            .WithSummary("Получить список треков с пагинацией")
            .Produces<PagedResponse<TrackResponse>>(StatusCodes.Status200OK);

        // GET /api/tracks/{id}
        group.MapGet("/{id:guid}", async (Guid id, ITrackService service, IMapper mapper) =>
            {
                var track = await service.GetByIdAsync(id);
                return track is null
                    ? Results.NotFound(new ErrorResponse { Message = "Трек не найден." })
                    : Results.Ok(mapper.Map(track));
            })
            .WithSummary("Получить трек по ID")
            .Produces<TrackResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        // GET /api/tracks/{id}/karts (без пагинации, так как картов обычно немного)
        group.MapGet("/{id:guid}/karts", async (Guid id, ITrackService service, IMapper mapper) =>
            {
                if (await service.GetByIdAsync(id) is null)
                    return Results.NotFound(new ErrorResponse { Message = "Трек не найден." });

                var karts = await service.GetKartsByTrackIdAsync(id);
                return Results.Ok(karts.Select(mapper.Map));
            })
            .WithSummary("Получить карты, принадлежащие треку")
            .Produces<IEnumerable<KartResponse>>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        // POST /api/tracks
        group.MapPost("/", async (CreateTrackRequest request, ITrackService service, IMapper mapper) =>
            {
                try
                {
                    var created = await service.AddAsync(request);
                    return Results.Created($"/api/tracks/{created.Id}", mapper.Map(created));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Создать трек")
            .Produces<TrackResponse>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        // PUT /api/tracks/{id}
        group.MapPut("/{id:guid}", async (Guid id, UpdateTrackRequest request, ITrackService service, IMapper mapper) =>
            {
                try
                {
                    var updated = await service.UpdateAsync(id, request);
                    return updated is null
                        ? Results.NotFound(new ErrorResponse { Message = "Трек не найден." })
                        : Results.Ok(mapper.Map(updated));
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Полностью обновить трек")
            .Produces<TrackResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        // PATCH /api/tracks/{id}
        group.MapPatch("/{id:guid}", async (Guid id, PatchTrackRequest request, ITrackService service, IMapper mapper) =>
            {
                var updated = await service.PatchAsync(id, request);
                return updated is null
                    ? Results.NotFound(new ErrorResponse { Message = "Трек не найден." })
                    : Results.Ok(mapper.Map(updated));
            })
            .WithSummary("Частично обновить трек")
            .Produces<TrackResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        // DELETE /api/tracks/{id}
        group.MapDelete("/{id:guid}", async (Guid id, ITrackService service) =>
            {
                try
                {
                    var deleted = await service.DeleteAsync(id);
                    return deleted
                        ? Results.NoContent()
                        : Results.NotFound(new ErrorResponse { Message = "Трек не найден." });
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Удалить трек")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}