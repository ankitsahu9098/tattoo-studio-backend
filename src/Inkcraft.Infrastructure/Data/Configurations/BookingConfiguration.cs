using Inkcraft.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Inkcraft.Infrastructure.Data.Configurations;

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.ToTable("Bookings");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.FullName).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(255).IsRequired();
        builder.Property(x => x.Phone).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Province).HasMaxLength(100);
        builder.Property(x => x.Service).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Artist).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Placement).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Message).HasColumnType("nvarchar(max)");
        builder.Property(x => x.ReferenceImageUrl).HasMaxLength(500);
        builder.Property(x => x.Status).HasMaxLength(20).HasConversion<string>();
    }
}
