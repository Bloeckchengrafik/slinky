using Microsoft.EntityFrameworkCore;

namespace Slinky.Api;

public class SlinkyDbContext : DbContext
{
    public DbSet<SharedLink> SharedLinks { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseInMemoryDatabase("SlinkyDb");
    }
}