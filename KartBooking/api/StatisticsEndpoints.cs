using KartBooking.dto.response;
using KartBooking.interfaces;

namespace KartBooking.api;

public static class StatisticsEndpoints
{
    public static RouteGroupBuilder MapStatisticsEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/statistics").WithTags("Statistics");

        // GET /api/statistics/top-racers?top=10
        group.MapGet("/top-racers", async (IStatisticsService service, int top = 10) =>
            {
                if (top < 1) top = 1;
                var result = await service.GetTopActiveRacersAsync(top);
                return Results.Ok(result);
            })
            .WithSummary("Топ активных гонщиков")
            .Produces<IEnumerable<TopRacerResponse>>(StatusCodes.Status200OK);

        // GET /api/statistics/customers/{id}
        group.MapGet("/customers/{id:guid}", async (Guid id, IStatisticsService service) =>
            {
                try
                {
                    var stats = await service.GetCustomerStatisticsAsync(id);
                    return Results.Ok(stats);
                }
                catch (InvalidOperationException ex)
                {
                    return Results.NotFound(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Статистика пользователя")
            .Produces<CustomerStatisticsResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}