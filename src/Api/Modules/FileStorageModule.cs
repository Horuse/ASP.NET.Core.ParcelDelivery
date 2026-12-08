using Infrastructure.Services;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Options;

namespace Api.Modules;

public static class FileStorageModule
{
    public static void ResolveFileStorageRoot(this IServiceCollection services, IWebHostEnvironment environment)
    {
        services.PostConfigure<FileStorageSettings>(settings =>
            settings.RootPath = Path.GetFullPath(settings.RootPath, environment.ContentRootPath));
    }

    public static void UseUploadedFiles(this WebApplication application)
    {
        var settings = application.Services.GetRequiredService<IOptions<FileStorageSettings>>().Value;
        Directory.CreateDirectory(settings.RootPath);

        application.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(settings.RootPath),
            RequestPath = settings.RequestPath
        });
    }
}
