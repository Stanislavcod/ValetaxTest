namespace ValetaxTest.Models
{
    public class TreeNode
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;

        public int TreeId { get; set; }
        public Tree Tree { get; set; } = null!;

        public int? ParentId { get; set; }
        public TreeNode? Parent { get; set; }

        public ICollection<TreeNode> Children { get; set; } = new List<TreeNode>();
    }
}
