using ValetaxTest.Services.Contracts;

namespace ValetaxTest.Endpoints;

public static class TreeEndpoints
{
    public static IEndpointRouteBuilder MapTreeEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api.user.tree.get", async (string treeName, ITreeService service, CancellationToken ct) =>
            {
                var tree = await service.GetTreeAsync(treeName, ct);
                return Results.Ok(tree);
            })
            .WithTags("user.tree");

        app.MapPost("/api.user.tree.node.create", async (string treeName, long? parentNodeId, string nodeName, ITreeService service, CancellationToken ct) =>
            {
                await service.CreateNodeByTreeNameAsync(treeName, parentNodeId, nodeName, ct);
                return Results.Ok();
            })
            .WithTags("user.tree.node");

        app.MapPost("/api.user.tree.node.delete", async (long nodeId, ITreeService service, CancellationToken ct) =>
            {
                await service.DeleteNodeAsync((int)nodeId, ct);
                return Results.Ok();
            })
            .WithTags("user.tree.node");

        app.MapPost("/api.user.tree.node.rename", async (long nodeId, string newNodeName, ITreeService service, CancellationToken ct) =>
            {
                await service.UpdateNodeAsync((int)nodeId, newNodeName, ct);
                return Results.Ok();
            })
            .WithTags("user.tree.node");

        return app;
    }
}

