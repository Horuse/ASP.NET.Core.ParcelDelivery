using Api.Modules.Errors;
using Api.Settings;
using FluentValidation;

namespace Api.Modules;

public static class SetupModule
{
    public static void SetupServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers(options =>
        {
            options.Filters.Add<EmptyRouteIdFilter>();
            options.Filters.Add<ValidationFilter>();
            options.Filters.Add<ValidationExceptionFilter>();
        });
        services.AddValidatorsFromAssemblyContaining<Program>();
        services.AddCors(configuration);
    }

    private static void AddCors(this IServiceCollection services, IConfiguration configuration)
    {
        var corsSettings = configuration.GetSection(CorsSettings.SectionName).Get<CorsSettings>() ?? new CorsSettings();
        services.Configure<CorsSettings>(configuration.GetSection(CorsSettings.SectionName));

        services.AddCors(options =>
            options.AddDefaultPolicy(policy =>
                policy.WithOrigins(corsSettings.AllowedOrigins)
                    .AllowAnyHeader()
                    .AllowAnyMethod()));
    }
}
