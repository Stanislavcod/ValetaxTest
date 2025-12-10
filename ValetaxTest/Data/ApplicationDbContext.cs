using Microsoft.EntityFrameworkCore;
using ValetaxTest.Models;

namespace ValetaxTest.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Tree> Trees { get; set; } = null!;
        public DbSet<TreeNode> TreeNodes { get; set; } = null!;
        public DbSet<ExceptionLog> ExceptionLogs { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TreeNode>()
                .HasOne(n => n.Parent)
                .WithMany(p => p.Children)
                .HasForeignKey(p => p.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TreeNode>()
                .HasOne(n => n.Tree)
                .WithMany(t => t.Nodes)
                .HasForeignKey(n => n.TreeId);

            base.OnModelCreating(modelBuilder);
        }
    }
}
