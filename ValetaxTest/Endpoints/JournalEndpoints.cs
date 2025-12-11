using Microsoft.AspNetCore.Mvc;
using ValetaxTest.Models.Dtos;
using ValetaxTest.Services.Contracts;

namespace ValetaxTest.Endpoints;

public static class JournalEndpoints
{
    public static IEndpointRouteBuilder MapJournalEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api.user.journal.getRange", async (int skip, int take, [FromBody]JournalFilter? filter, IJournalService service, CancellationToken ct) =>
            {
                var result = await service.GetRangeAsync(skip, take, filter, ct);
                return Results.Ok(result);
            })
            .WithTags("user.journal");

        app.MapPost("/api.user.journal.getSingle", async (long id, IJournalService service, CancellationToken ct) =>
            {
                var result = await service.GetSingleAsync(id, ct);
                return Results.Ok(result);
            })
            .WithTags("user.journal");

        return app;
    }
}
