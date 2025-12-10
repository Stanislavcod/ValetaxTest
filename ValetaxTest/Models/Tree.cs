namespace ValetaxTest.Models
{
    public class Tree
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public ICollection<TreeNode> Nodes { get; set; } = new List<TreeNode>();
    }
}
