namespace Inkcraft.Core.Interfaces;

public interface IMediaService
{
    Task<string> UploadAsync(Stream fileStream, string fileName, string contentType);
    Task DeleteAsync(string fileUrl);
    string GetFileUrl(string fileName);
}
