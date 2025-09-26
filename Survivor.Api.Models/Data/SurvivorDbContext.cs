using Microsoft.EntityFrameworkCore;
using Survivor.Api.Models;

namespace Survivor.Api.Data;

public class SurvivorDbContext : DbContext
{
    public SurvivorDbContext(DbContextOptions<SurvivorDbContext> options) : base(options) { }

    public DbSet<Competitor> Competitors => Set<Competitor>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Competitor>().ToTable("Competitors");
        b.Entity<Category>().ToTable("Categories");

        b.Entity<Competitor>()
            .HasOne(x => x.Category)
            .WithMany(c => c.Competitors)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Soft delete: listelerde IsDeleted=false olanlar gelsin
        b.Entity<Competitor>().HasQueryFilter(x => !x.IsDeleted);
        b.Entity<Category>().HasQueryFilter(x => !x.IsDeleted);
    }
}
