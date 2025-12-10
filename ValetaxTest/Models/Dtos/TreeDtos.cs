namespace ValetaxTest.Models.Dtos;

public record MNode(long Id, string Name, List<MNode> Children);
public record MTreeNode(long Id,string Name, long? ParentId, List<MTreeNode> Children);

