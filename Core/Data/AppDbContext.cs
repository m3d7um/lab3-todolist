using Microsoft.EntityFrameworkCore;
using ToDoList.Core.Models;

namespace ToDoList.Core.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>()
            .Property(c => c.Name).IsRequired().HasMaxLength(60);

        modelBuilder.Entity<Category>()
            .Property(c => c.Color).IsRequired().HasMaxLength(9);

        modelBuilder.Entity<TaskItem>()
            .Property(t => t.Title).IsRequired().HasMaxLength(200);

        modelBuilder.Entity<TaskItem>()
            .HasOne(t => t.Category)
            .WithMany(c => c.Tasks)
            .HasForeignKey(t => t.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<TaskItem>()
            .HasOne(t => t.Parent)
            .WithMany(t => t.Children)
            .HasForeignKey(t => t.ParentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
