using Game.Domain.Models;
using Game.Storage.Configuration;
using Microsoft.EntityFrameworkCore;

namespace Game.Storage;

public class GameContext : DbContext
{
    public GameContext(DbContextOptions<GameContext> options) : base(options)
    {
    }
    
    public DbSet<Domain.Models.Game> Games { get; set; }
    public DbSet<Studio> Studios { get; set; }
    public DbSet<Country> Countries { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GameContext).Assembly);
    }
}