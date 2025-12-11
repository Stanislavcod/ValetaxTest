using Microsoft.EntityFrameworkCore;
using ValetaxTest.Abstractions.Repositories;
using ValetaxTest.Exceptions;
using ValetaxTest.Infrastructure.Specifications;
using ValetaxTest.Models;
using ValetaxTest.Models.Dtos;
using ValetaxTest.Services.Contracts;

namespace ValetaxTest.Services;

public class TreeService : ITreeService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRepository<Tree> _treeRepository;
    private readonly IRepository<TreeNode> _treeNodeRepository;

    public TreeService(IUnitOfWork unitOfWork, IRepository<Tree> treeRepository, IRepository<TreeNode> treeNodeRepository)
    {
        _unitOfWork = unitOfWork;
        _treeRepository = treeRepository;
        _treeNodeRepository = treeNodeRepository;
    }

    public async Task<MNode> GetTreeAsync(string treeName, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(treeName))
            throw new SecureException("Tree name is required.");

        var tree = await _treeRepository.GetAsync(new TreeSpec<Tree>(t => t.Name == treeName));
        if (tree is null)
        {
            tree = new Tree { Name = treeName };
            await _treeRepository.AddAsync(tree);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        var nodes = await _treeNodeRepository.ListAsync(new TreeSpec<TreeNode>(n => n.TreeId == tree.Id));
        var dto = BuildTreeDto(tree, nodes);
        return dto;
    }

    public async Task CreateNodeByTreeNameAsync(string treeName, long? parentNodeId, string nodeName, CancellationToken cancellationToken)
    {
        var tree = await GetOrCreateTreeByNameAsync(treeName, cancellationToken);
        TreeNode? parent = null;
        if (parentNodeId.HasValue)
        {
            parent = await _treeNodeRepository.GetAsync((int)parentNodeId.Value)
                     ?? throw new SecureException($"Parent node {parentNodeId.Value} not found");

            if (parent.TreeId != tree.Id)
                throw new SecureException("Parent node belongs to another tree");
        }

        await EnsureUniqueSiblingName(_treeNodeRepository, tree.Id, parentNodeId.HasValue ? (int?)parentNodeId.Value : null, nodeName, cancellationToken);

        var node = new TreeNode
        {
            Name = nodeName,
            TreeId = tree.Id,
            ParentId = parent?.Id,
        };

        await _treeNodeRepository.AddAsync(node);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateNodeAsync(int id, string name, CancellationToken cancellationToken)
    {
        var node = await _treeNodeRepository.GetAsync(id) ?? throw new SecureException($"Node {id} not found");

        if (!string.IsNullOrWhiteSpace(name))
        {
            await EnsureUniqueSiblingName(_treeNodeRepository, node.TreeId, node.ParentId, name, cancellationToken, excludeNodeId: id);
            node.Name = name;
        }

        _treeNodeRepository.Update(node);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteNodeAsync(int id, CancellationToken cancellationToken)
    {
        var node = await _treeNodeRepository.GetAsync(id) ?? throw new SecureException($"Node {id} not found");

        _treeNodeRepository.Remove(node);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<Tree> GetOrCreateTreeByNameAsync(string treeName, CancellationToken cancellationToken)
    {
        var existing = await _treeRepository.GetAsync(new TreeSpec<Tree>(t => t.Name == treeName));
        if (existing != null)
            return existing;

        var tree = new Tree { Name = treeName };
        await _treeRepository.AddAsync(tree);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return tree;
    }

    private static MNode BuildTreeDto(Tree tree, IReadOnlyList<TreeNode> nodes)
    {
        var lookup = nodes.ToLookup(n => n.ParentId);

        List<MNode> BuildChildren(int? parentId) =>
            lookup[parentId].Select(child => new MNode(child.Id, child.Name, BuildChildren(child.Id))).ToList();

        return new MNode(tree.Id, tree.Name, BuildChildren(null));
    }

    private static async Task EnsureUniqueSiblingName(
        IRepository<TreeNode> repo,
        int treeId,
        int? parentId,
        string name,
        CancellationToken ct,
        int? excludeNodeId = null)
    {
        var conflict = await repo.Query()
            .Where(n => n.TreeId == treeId)
            .Where(n => n.ParentId == parentId)
            .Where(n => n.Name == name)
            .Where(n => excludeNodeId == null || n.Id != excludeNodeId)
            .AnyAsync(ct);

        if (conflict)
            throw new SecureException("Node name must be unique among siblings");
    }
}

