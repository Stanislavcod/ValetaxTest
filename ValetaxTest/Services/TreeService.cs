using Microsoft.EntityFrameworkCore;
using ValetaxTest.Abstractions.Repositories;
using ValetaxTest.Abstractions.Specifications;
using ValetaxTest.Exceptions;
using ValetaxTest.Models;
using ValetaxTest.Models.Dtos;

namespace ValetaxTest.Services;

public class TreeService
{
    private readonly IUnitOfWork _unitOfWork;

    public TreeService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<MNode> GetTreeAsync(string treeName, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(treeName))
        {
            throw new SecureException("Tree name is required.");
        }

        var treeRepo = _unitOfWork.Repository<Tree>();
        var nodeRepo = _unitOfWork.Repository<TreeNode>();

        var tree = await treeRepo.FirstOrDefaultAsync(new TreeSpec<Tree>(t => t.Name == treeName));
        if (tree is null)
        {
            tree = new Tree { Name = treeName };
            await treeRepo.AddAsync(tree);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        var nodes = await nodeRepo.ListAsync(new TreeSpec<TreeNode>(n => n.TreeId == tree.Id));
        var dto = BuildTreeDto(tree, nodes);
        return dto;
    }

    public async Task<MTreeNode> CreateNodeByTreeNameAsync(string treeName, long? parentNodeId, string nodeName, CancellationToken cancellationToken)
    {
        var tree = await GetOrCreateTreeByNameAsync(treeName, cancellationToken);
        TreeNode? parent = null;
        if (parentNodeId.HasValue)
        {
            parent = await _unitOfWork.Repository<TreeNode>().GetByIdAsync((int)parentNodeId.Value)
                     ?? throw new SecureException($"Parent node {parentNodeId.Value} not found");

            if (parent.TreeId != tree.Id)
            {
                throw new SecureException("Parent node belongs to another tree");
            }
        }

        await EnsureUniqueSiblingName(_unitOfWork.Repository<TreeNode>(), tree.Id, parentNodeId.HasValue ? (int?)parentNodeId.Value : null, nodeName, cancellationToken);


        var node = new TreeNode
        {
            Name = nodeName,
            TreeId = tree.Id,
            ParentId = parent?.Id,
        };

        await _unitOfWork.Repository<TreeNode>().AddAsync(node);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var allNodes = await _unitOfWork.Repository<TreeNode>()
         .ListAsync(new TreeSpec<TreeNode>(n => n.TreeId == tree.Id));

        return BuildNodeDto(node.Id, allNodes);
    }

    public async Task<MTreeNode> UpdateNodeAsync(int id, string name, CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.Repository<TreeNode>();
        var node = await repo.GetByIdAsync(id) ?? throw new SecureException($"Node {id} not found");

        if (!string.IsNullOrWhiteSpace(name))
        {
            await EnsureUniqueSiblingName(repo, node.TreeId, node.ParentId, name, cancellationToken, excludeNodeId: id);
            node.Name = name;
        }

        repo.Update(node);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var allNodes = await repo.ListAsync(new TreeSpec<TreeNode>(n => n.TreeId == node.TreeId));
        return BuildNodeDto(node.Id, allNodes);
    }

    public async Task DeleteNodeAsync(int id, CancellationToken cancellationToken)
    {
        var nodeRepo = _unitOfWork.Repository<TreeNode>();
        var node = await nodeRepo.GetByIdAsync(id) ?? throw new SecureException($"Node {id} not found");

        var hasChildren = await nodeRepo.Query()
        .AnyAsync(n => n.ParentId == node.Id, cancellationToken);

        if (hasChildren)
            throw new SecureException("You have to delete all children nodes first");

        nodeRepo.Remove(node);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<Tree> GetOrCreateTreeByNameAsync(string treeName, CancellationToken cancellationToken)
    {
        var treeRepo = _unitOfWork.Repository<Tree>();
        var existing = await treeRepo.FirstOrDefaultAsync(new TreeSpec<Tree>(t => t.Name == treeName));
        if (existing != null)
        {
            return existing;
        }

        var tree = new Tree { Name = treeName };
        await treeRepo.AddAsync(tree);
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

    private static MTreeNode BuildNodeDto(int rootId, IReadOnlyList<TreeNode> nodes)
    {
        var lookup = nodes.ToLookup(n => n.ParentId);

        List<MTreeNode> BuildChildren(int? parentId) =>
            lookup[parentId].Select(child => BuildNodeDto(child.Id, nodes)).ToList();

        var rootNode = nodes.First(n => n.Id == rootId);
        return new MTreeNode(rootNode.Id, rootNode.Name, rootNode.ParentId, BuildChildren(rootId));
    }

    private static async Task EnsureUniqueSiblingName(
        IRepository<TreeNode> repo,
        int treeId,
        int? parentId,
        string name,
        CancellationToken ct,
        int? excludeNodeId = null)
    {
        var spec = new TreeSpec<TreeNode>(n => n.TreeId == treeId);
        var nodes = await repo.ListAsync(spec);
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

