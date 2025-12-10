using ValetaxTest.Models.Dtos;
using ValetaxTest.Services;

namespace ValetaxTest.Endpoints;

public static class TreeEndpoints
{
    public static IEndpointRouteBuilder MapTreeEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api.user.tree.get", async (string treeName, TreeService service, CancellationToken ct) =>
            {
                var tree = await service.GetTreeAsync(treeName, ct);
                return Results.Ok(tree);
            })
            .WithTags("user.tree");

        app.MapPost("/api.user.tree.node.create", async (string treeName, long? parentNodeId, string nodeName, TreeService service, CancellationToken ct) =>
            {
                var node = await service.CreateNodeByTreeNameAsync(treeName, parentNodeId, nodeName, ct);
                return Results.Ok(node);
            })
            .WithTags("user.tree.node");

        app.MapDelete("/api.user.tree.node.delete", async (long nodeId, TreeService service, CancellationToken ct) =>
            {
                await service.DeleteNodeAsync((int)nodeId, ct);
                return Results.Ok();
            })
            .WithTags("user.tree.node");

        app.MapPatch("/api.user.tree.node.rename", async (long nodeId, string newNodeName, TreeService service, CancellationToken ct) =>
            {
                await service.UpdateNodeAsync((int)nodeId, newNodeName, ct);
                return Results.Ok();
            })
            .WithTags("user.tree.node");

        return app;
    }
}

