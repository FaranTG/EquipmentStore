using EquipmentStore.Core.Interfaces.Providers;
using EquipmentStore.Shared.Responses;
using Microsoft.AspNetCore.Http.HttpResults;

namespace EquipmentStore.Api.Endpoints;

public static class FileEndpoints
{
    private const string GroupRoute = "/api/files";
    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 МБ

    private const string EmptyFileMessage = "Файл не выбран или пуст";
    private const string FileTooLargeMessage = "Размер файла не должен превышать 5 МБ";
    private const string InvalidExtensionMessage = "Допустимы только изображения форматов JPG, JPEG, PNG и WEBP";

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg",
        ".jpeg",
        ".png",
        ".webp"
    };

    public static void MapFileEndpoints(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup(GroupRoute)
            .WithTags("Files")
            .RequireAuthorization();

        group.MapPost("/upload", UploadImageAsync)
            .DisableAntiforgery();
    }

    private static async Task<Results<Ok<ApiResponse<string>>, BadRequest<ApiResponse<string>>>> UploadImageAsync(
        IFormFile file,
        IFileStorageService fileStorageService,
        CancellationToken ct)
    {
        if (file.Length == 0)
        {
            return TypedResults.BadRequest(ApiResponse<string>.Fail(EmptyFileMessage));
        }

        if (file.Length > MaxFileSizeBytes)
        {
            return TypedResults.BadRequest(ApiResponse<string>.Fail(FileTooLargeMessage));
        }

        string extension = Path.GetExtension(file.FileName);
        if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension))
        {
            return TypedResults.BadRequest(ApiResponse<string>.Fail(InvalidExtensionMessage));
        }

        await using Stream stream = file.OpenReadStream();
        string fileUrl = await fileStorageService.SaveFileAsync(stream, file.FileName, ct);

        return TypedResults.Ok(ApiResponse<string>.Success(fileUrl));
    }
}