using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using million_property_domain.Entities;
using million_property_infrastructure.Contexts.Converters;

namespace million_property_infrastructure.Configurations;

internal sealed class OwnerConfig : IEntityTypeConfiguration<Owner>
{
    public void Configure(EntityTypeBuilder<Owner> b)
    {
        b.ToTable("Owner");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id)
            .HasConversion(ValueObjectConverters.OwnerIdConverter)
            .ValueGeneratedNever();

        b.Property(x => x.Name).IsRequired().HasMaxLength(200);
        b.Property(x => x.Address).IsRequired().HasMaxLength(300);
        b.Property(x => x.Photo).HasMaxLength(500);
        b.Property(x => x.Birthday)
            .HasColumnType("date"); // DateOnly -> date
    }
}
