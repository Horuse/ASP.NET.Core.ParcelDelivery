using Application.Common.Interfaces.Services;
using Microsoft.Extensions.Options;

namespace Infrastructure.Services;

public class LocalFileStorage(IOptions<FileStorageSettings> settings) : IFileStorage
{
    public async Task Upload(string path, Stream content, CancellationToken cancellationToken)
    {
        var fullPath = Path.Combine(settings.Value.RootPath, path);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        await using var file = File.Create(fullPath);
        await content.CopyToAsync(file, cancellationToken);
    }
}
