using ValetaxTest.Models.Dtos;

namespace ValetaxTest.Services.Contracts;

public interface ITreeService
{
    Task<MNode> GetAsync(string treeName, CancellationToken cancellationToken);
    Task CreateNodeAsync(string treeName, long? parentNodeId, string nodeName, CancellationToken cancellationToken);
    Task UpdateNodeAsync(int id, string name, CancellationToken cancellationToken);
    Task DeleteNodeAsync(int id, CancellationToken cancellationToken);
}

