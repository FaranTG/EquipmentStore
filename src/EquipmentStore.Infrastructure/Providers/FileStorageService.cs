using EquipmentStore.Core.Interfaces.Providers;

namespace EquipmentStore.Infrastructure.Providers;

public class FileStorageService : IFileStorageService
{
    private const string UploadsFolder = "uploads";
    private readonly string _webRootPath;

    public FileStorageService(string webRootPath)
    {
        _webRootPath = webRootPath;
    }

    public async Task<string> SaveFileAsync(
        Stream fileStream,
        string fileName,
        CancellationToken ct = default)
    {
        string uploadsDirectory = Path.Combine(_webRootPath, UploadsFolder);
        Directory.CreateDirectory(uploadsDirectory);

        string extension = Path.GetExtension(fileName);
        string uniqueFileName = $"{Guid.NewGuid()}{extension}";
        string fullPath = Path.Combine(uploadsDirectory, uniqueFileName);

        await using FileStream destinationStream = new(fullPath, FileMode.Create);
        await fileStream.CopyToAsync(destinationStream, ct);

        return $"/{UploadsFolder}/{uniqueFileName}";
    }

    public Task DeleteFileAsync(string? fileUrl, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(fileUrl))
        {
            return Task.CompletedTask;
        }

        string relativePath = fileUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        string fullPath = Path.Combine(_webRootPath, relativePath);

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return Task.CompletedTask;
    }
}