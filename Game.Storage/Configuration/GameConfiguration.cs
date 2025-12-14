using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Game.Storage.Configuration;

public class GameConfiguration : IEntityTypeConfiguration<Domain.Models.Game>
{
    public void Configure(EntityTypeBuilder<Domain.Models.Game> builder)
    {
        builder.HasKey(g => g.Id);
        
        builder.HasIndex(g => g.Title)
            .IsUnique();
        
        builder.Property(g => g.Title)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(g => g.Studio)
            .HasMaxLength(100)
            .IsRequired();
    }
}