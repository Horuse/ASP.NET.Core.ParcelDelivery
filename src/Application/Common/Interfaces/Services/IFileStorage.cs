namespace Application.Common.Interfaces.Services;

public interface IFileStorage
{
    Task Upload(string path, Stream content, CancellationToken cancellationToken);
}
