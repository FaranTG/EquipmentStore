using System.Net;
using EquipmentStore.Shared.Responses;

namespace EquipmentStore.Frontend.Extensions;

public static class ApiResponseExtensions
{
    private const string UnauthorizedMessage = "Сессия истекла. Необходимо войти в систему";
    private const string ForbiddenMessage = "Недостаточно прав для выполнения операции";
    private const string NetworkErrorMessage = "Не удалось связаться с сервером";

    public static async Task<ApiResponse> ExtractApiResponse(this Task<HttpResponseMessage> responseTask)
    {
        try
        {
            using HttpResponseMessage response = await responseTask;

            if (GetErrorMessage(response.StatusCode) is { } statusError)
            {
                return ApiResponse.Fail(statusError);
            }

            ApiResponse? result = await response.Content.ReadFromJsonAsync<ApiResponse>();
            return result ?? ApiResponse.Fail(FormatServerError(response.StatusCode));
        }
        catch (HttpRequestException)
        {
            return ApiResponse.Fail(NetworkErrorMessage);
        }
    }

    public static async Task<ApiResponse<T>> ExtractApiResponse<T>(this Task<HttpResponseMessage> responseTask)
    {
        try
        {
            using HttpResponseMessage response = await responseTask;

            if (GetErrorMessage(response.StatusCode) is { } statusError)
            {
                return ApiResponse<T>.Fail(statusError);
            }

            ApiResponse<T>? result = await response.Content.ReadFromJsonAsync<ApiResponse<T>>();
            return result ?? ApiResponse<T>.Fail(FormatServerError(response.StatusCode));
        }
        catch (HttpRequestException)
        {
            return ApiResponse<T>.Fail(NetworkErrorMessage);
        }
    }

    private static string? GetErrorMessage(HttpStatusCode statusCode) => statusCode switch
    {
        HttpStatusCode.Unauthorized => UnauthorizedMessage,
        HttpStatusCode.Forbidden => ForbiddenMessage,
        _ => null
    };

    private static string FormatServerError(HttpStatusCode statusCode) =>
        $"Ошибка сервера: {(int)statusCode}";
}