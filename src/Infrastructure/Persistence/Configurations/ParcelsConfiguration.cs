using Domain.Parcels;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ParcelsConfiguration : IEntityTypeConfiguration<Parcel>
{
    public void Configure(EntityTypeBuilder<Parcel> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(x => x.Value, x => new ParcelId(x));

        builder.Property(x => x.TrackingNumber)
            .HasColumnType("varchar(20)")
            .IsRequired();

        builder.HasIndex(x => x.TrackingNumber)
            .IsUnique();

        builder.Property(x => x.RecipientName)
            .HasColumnType("varchar(255)")
            .IsRequired();

        builder.Property(x => x.Weight)
            .HasColumnType("numeric(10,2)")
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasColumnType("varchar(50)")
            .IsRequired();

        builder.Property(x => x.ShippedAt)
            .HasConversion(new DateTimeUtcConverter());

        builder.Property(x => x.CreatedAt)
            .HasConversion(new DateTimeUtcConverter())
            .HasDefaultValueSql("timezone('utc', now())")
            .IsRequired();
    }
}
