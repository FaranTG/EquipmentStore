using EquipmentStore.Frontend.Extensions;
using EquipmentStore.Shared.DTOs.Auth;
using EquipmentStore.Shared.Responses;

namespace EquipmentStore.Frontend.Clients;

public class AuthClient(HttpClient httpClient)
{
    private const string BaseUrl = "api/auth";

    public Task<ApiResponse> RegisterAsync(RegisterRequest request) =>
        httpClient.PostAsJsonAsync($"{BaseUrl}/register", request)
            .ExtractApiResponse();

    public Task<ApiResponse<AuthResponse>> LoginAsync(LoginRequest request) =>
        httpClient.PostAsJsonAsync($"{BaseUrl}/login", request)
            .ExtractApiResponse<AuthResponse>();
}