using Application.Common.Interfaces;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Infrastructure.Persistence;

public static class ConfigurePersistenceServices
{
    public static void AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
        dataSourceBuilder.EnableDynamicJson();
        var dataSource = dataSourceBuilder.Build();

        services.AddDbContext<ApplicationDbContext>(options => options
            .UseNpgsql(
                dataSource,
                builder => builder.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName))
            .UseSnakeCaseNamingConvention()
            .ConfigureWarnings(warnings =>
            {
                warnings.Ignore(CoreEventId.ManyServiceProvidersCreatedWarning);
                warnings.Ignore(RelationalEventId.PendingModelChangesWarning);
            }));

        services.AddScoped<ApplicationDbContextInitialiser>();
        services.AddRepositories();
    }

    private static void AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<ParcelRepository>();
        services.AddScoped<IParcelRepository>(provider => provider.GetRequiredService<ParcelRepository>());
        services.AddScoped<IParcelQueries>(provider => provider.GetRequiredService<ParcelRepository>());

        services.AddScoped<BranchRepository>();
        services.AddScoped<IBranchRepository>(provider => provider.GetRequiredService<BranchRepository>());
        services.AddScoped<IBranchQueries>(provider => provider.GetRequiredService<BranchRepository>());

        services.AddScoped<ParcelPhotoRepository>();
        services.AddScoped<IParcelPhotoRepository>(provider => provider.GetRequiredService<ParcelPhotoRepository>());
        services.AddScoped<IParcelPhotoQueries>(provider => provider.GetRequiredService<ParcelPhotoRepository>());
        services.AddScoped<IUnitOfWork, UnitOfWork>();
    }
}
