using Microsoft.EntityFrameworkCore;
using NbaStats.Domain.Entities;

namespace NbaStats.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Team> Teams => Set<Team>();
    public DbSet<Player> Players => Set<Player>();
    public DbSet<PlayerGameStats> GameStats => Set<PlayerGameStats>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Team>(e =>
        {
            e.Property(t => t.Id).ValueGeneratedNever();
            e.Property(t => t.Name).HasMaxLength(100).IsRequired();
            e.Property(t => t.Nickname).HasMaxLength(50);
            e.Property(t => t.Code).HasMaxLength(10);
            e.Property(t => t.City).HasMaxLength(100);
        });

        modelBuilder.Entity<Player>(e =>
        {
            e.Property(p => p.Id).ValueGeneratedNever();
            e.Property(p => p.FirstName).HasMaxLength(100).IsRequired();
            e.Property(p => p.LastName).HasMaxLength(100).IsRequired();
            e.HasIndex(p => new { p.LastName, p.FirstName });
        });

        modelBuilder.Entity<PlayerGameStats>(e =>
        {
            e.HasIndex(s => new { s.PlayerId, s.GameId }).IsUnique();
            e.HasIndex(s => new { s.TeamId, s.Season });
            e.HasIndex(s => new { s.PlayerId, s.Season });
        });
    }
}