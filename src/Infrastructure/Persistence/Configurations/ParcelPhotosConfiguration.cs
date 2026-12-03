using Domain.Parcels;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ParcelPhotosConfiguration : IEntityTypeConfiguration<ParcelPhoto>
{
    public void Configure(EntityTypeBuilder<ParcelPhoto> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(x => x.Value, x => new ParcelPhotoId(x));
        builder.Property(x => x.ParcelId).HasConversion(x => x.Value, x => new ParcelId(x));

        builder.Property(x => x.OriginalName)
            .HasColumnType("varchar(255)")
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasConversion(new DateTimeUtcConverter())
            .HasDefaultValueSql("timezone('utc', now())")
            .IsRequired();
    }
}
