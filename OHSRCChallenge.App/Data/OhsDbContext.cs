namespace OHSRCChallenge.App.Data;

using Microsoft.EntityFrameworkCore;
using OHSRCChallenge.App.Data.Entities;

public class OhsDbContext(DbContextOptions<OhsDbContext> options) : DbContext(options)
{
    public DbSet<CommitteeEntity> Committees { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CommitteeEntity>(entity =>
        {
            entity.HasKey(e => e.CommitteeId);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(1000);
        });
    }
}
