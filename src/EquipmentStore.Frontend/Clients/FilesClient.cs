using System.Net.Http.Headers;
using EquipmentStore.Frontend.Extensions;
using EquipmentStore.Shared.Responses;
using Microsoft.AspNetCore.Components.Forms;

namespace EquipmentStore.Frontend.Clients;

public class FilesClient(HttpClient httpClient)
{
    private const string BaseUrl = "api/files";
    private const long MaxFileSizeBytes = 5 * 1024 * 1024;

    public async Task<ApiResponse<string>> UploadImageAsync(IBrowserFile file)
    {
        using MultipartFormDataContent content = new();
        await using Stream stream = file.OpenReadStream(MaxFileSizeBytes);
        using StreamContent fileContent = new(stream);

        fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
        content.Add(fileContent, "file", file.Name);

        return await httpClient.PostAsync($"{BaseUrl}/upload", content)
            .ExtractApiResponse<string>();
    }
}