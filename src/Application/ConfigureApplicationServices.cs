using Application.Parcels.Services.Abstract;
using Application.Parcels.Services.Implementation;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class ConfigureApplicationServices
{
    public static void AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IParcelService, ParcelService>();
        services.AddSingleton<ITrackingNumberGenerator, TrackingNumberGenerator>();
    }
}
