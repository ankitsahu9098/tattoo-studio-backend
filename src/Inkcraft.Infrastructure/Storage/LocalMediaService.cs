using Inkcraft.Core.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Inkcraft.Infrastructure.Storage;

public class LocalMediaService : IMediaService
{
    private readonly string _storagePath;
    private readonly string _baseUrl;

    public LocalMediaService(string storagePath, string baseUrl)
    {
        _storagePath = storagePath;
        _baseUrl = baseUrl.TrimEnd('/');
    }

    public async Task<string> UploadAsync(Stream fileStream, string fileName, string contentType)
    {
        var uniqueName = $"{Guid.NewGuid()}_{fileName}";
        var filePath = Path.Combine(_storagePath, uniqueName);

        Directory.CreateDirectory(_storagePath);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await fileStream.CopyToAsync(stream);

        return $"{_baseUrl}/uploads/{uniqueName}";
    }

    public Task DeleteAsync(string fileUrl)
    {
        var fileName = Path.GetFileName(fileUrl);
        var filePath = Path.Combine(_storagePath, fileName);

        if (File.Exists(filePath))
            File.Delete(filePath);

        return Task.CompletedTask;
    }

    public string GetFileUrl(string fileName)
    {
        return $"{_baseUrl}/uploads/{fileName}";
    }
}
