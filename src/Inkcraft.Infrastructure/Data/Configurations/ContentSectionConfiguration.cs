using Inkcraft.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Inkcraft.Infrastructure.Data.Configurations;

public class ContentSectionConfiguration : IEntityTypeConfiguration<ContentSection>
{
    public void Configure(EntityTypeBuilder<ContentSection> builder)
    {
        builder.ToTable("ContentSections");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Page).HasMaxLength(100).IsRequired();
        builder.Property(x => x.SectionKey).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Content).HasColumnType("nvarchar(max)").IsRequired();
        builder.HasIndex(x => new { x.Page, x.SectionKey }).IsUnique();
    }
}
