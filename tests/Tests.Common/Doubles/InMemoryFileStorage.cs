using System.Collections.Concurrent;
using Application.Common.Interfaces.Services;

namespace Tests.Common.Doubles;

public class InMemoryFileStorage : IFileStorage
{
    private readonly ConcurrentDictionary<string, byte[]> _files = new();

    public IReadOnlyDictionary<string, byte[]> Files => _files;

    public async Task Upload(string path, Stream content, CancellationToken cancellationToken)
    {
        using var memory = new MemoryStream();
        await content.CopyToAsync(memory, cancellationToken);
        _files[path] = memory.ToArray();
    }
}
