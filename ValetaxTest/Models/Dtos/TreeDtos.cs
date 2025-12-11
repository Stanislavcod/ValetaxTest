namespace ValetaxTest.Models.Dtos;

public record MNode(long Id, string Name, List<MNode> Children);

