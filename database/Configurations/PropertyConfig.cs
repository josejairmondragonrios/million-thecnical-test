using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using million_property_domain.Entities;
using million_property_infrastructure.Contexts.Converters;

namespace million_property_infrastructure.Configurations;

internal sealed class PropertyConfig : IEntityTypeConfiguration<Property>
{
    public void Configure(EntityTypeBuilder<Property> b)
    {
        b.ToTable("Property");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id)
            .HasConversion(ValueObjectConverters.PropertyIdConverter)
            .ValueGeneratedNever();

        b.Property(x => x.Name).IsRequired().HasMaxLength(200);
        b.Property(x => x.Address).IsRequired().HasMaxLength(300);
        b.Property(x => x.CodeInternal).IsRequired().HasMaxLength(100);
        b.HasIndex(x => x.CodeInternal).IsUnique();

        b.Property(x => x.Year).IsRequired();

        b.Property(x => x.Price)
            .HasConversion(ValueObjectConverters.MoneyAmountConverter)
            .HasColumnName("Price")
            .HasPrecision(18, 2);

        b.Property(x => x.OwnerId)
            .HasConversion(ValueObjectConverters.OwnerIdConverter)
            .HasColumnName("IdOwner");

        b.HasIndex(x => x.OwnerId);

        // Relaciones 1..N con hijos (sin navegación inversa en hijos)
        b.HasMany(x => x.Images)
            .WithOne()
            .HasForeignKey(i => i.PropertyId)
            .OnDelete(DeleteBehavior.Cascade);

        b.HasMany(x => x.Traces)
            .WithOne()
            .HasForeignKey(t => t.PropertyId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
