using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using million_property_domain.Entities;
using million_property_infrastructure.Converters;

namespace million_property_infrastructure.Configurations;

internal sealed class PropertyTraceConfig : IEntityTypeConfiguration<PropertyTrace>
{
    public void Configure(EntityTypeBuilder<PropertyTrace> b)
    {
        b.ToTable("PropertyTrace");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id)
            .HasConversion(ValueObjectConverters.PropertyTraceIdConverter)
            .ValueGeneratedNever();

        b.Property(x => x.PropertyId)
            .HasConversion(ValueObjectConverters.PropertyIdConverter)
            .HasColumnName("IdProperty");

        b.Property(x => x.DateSale).HasColumnType("date");
        b.Property(x => x.Name).IsRequired().HasMaxLength(200);

        b.Property(x => x.Value)
            .HasConversion(ValueObjectConverters.MoneyAmountConverter)
            .HasColumnName("Value")
            .HasPrecision(18, 2);

        b.Property(x => x.Tax).HasPrecision(18, 2);

        b.HasIndex(x => x.PropertyId);
        b.HasIndex(x => x.DateSale);
    }
}
