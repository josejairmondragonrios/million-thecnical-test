using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using million_property_domain.Entities;
using million_property_infrastructure.Converters;

namespace million_property_infrastructure.Configurations;

internal sealed class PropertyImageConfig : IEntityTypeConfiguration<PropertyImage>
{
    public void Configure(EntityTypeBuilder<PropertyImage> b)
    {
        b.ToTable("PropertyImage");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id)
            .HasConversion(ValueObjectConverters.PropertyImageIdConverter)
            .ValueGeneratedNever();

        b.Property(x => x.PropertyId)
            .HasConversion(ValueObjectConverters.PropertyIdConverter)
            .HasColumnName("IdProperty");

        b.Property(x => x.File).IsRequired().HasMaxLength(500);
        b.Property(x => x.Enabled).IsRequired();

        b.HasIndex(x => new { x.PropertyId, x.Enabled });
    }
}
