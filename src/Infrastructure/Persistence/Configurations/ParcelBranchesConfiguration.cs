using Domain.Branches;
using Domain.Parcels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ParcelBranchesConfiguration : IEntityTypeConfiguration<ParcelBranch>
{
    public void Configure(EntityTypeBuilder<ParcelBranch> builder)
    {
        builder.HasKey(x => new { x.BranchId, x.ParcelId });

        builder.Property(x => x.ParcelId).HasConversion(x => x.Value, x => new ParcelId(x));
        builder.Property(x => x.BranchId).HasConversion(x => x.Value, x => new BranchId(x));

        builder.Property(x => x.StopOrder)
            .IsRequired();

        builder.HasOne(x => x.Branch)
            .WithMany()
            .HasForeignKey(x => x.BranchId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
