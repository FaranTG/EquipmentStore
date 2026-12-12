namespace EquipmentStore.Core.Interfaces.Providers;

public interface IFileStorageService
{
    Task<string> SaveFileAsync(Stream fileStream, string fileName, CancellationToken ct = default);
    Task DeleteFileAsync(string? fileUrl, CancellationToken ct = default);
}