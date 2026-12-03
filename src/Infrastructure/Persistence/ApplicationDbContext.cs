using System.Reflection;
using Domain.Branches;
using Domain.Parcels;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
    public DbSet<Parcel> Parcels { get; init; }
    public DbSet<Branch> Branches { get; init; }
    public DbSet<ParcelBranch> ParcelBranches { get; init; }
    public DbSet<ParcelPhoto> ParcelPhotos { get; init; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}
