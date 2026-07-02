using Inkcraft.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Inkcraft.Infrastructure.Data.Configurations;

public class PriceTierConfiguration : IEntityTypeConfiguration<PriceTier>
{
    public void Configure(EntityTypeBuilder<PriceTier> builder)
    {
        builder.ToTable("PriceTiers");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Key).HasMaxLength(50).IsRequired();
        builder.HasIndex(x => x.Key).IsUnique();
        builder.Property(x => x.Label).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Price).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Size).HasMaxLength(200);
        builder.Property(x => x.Features).HasMaxLength(1000);
        builder.Property(x => x.EstimatedTime).HasMaxLength(200);
    }
}
