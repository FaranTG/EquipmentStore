using EquipmentStore.Shared.DTOs.Auth;
using EquipmentStore.Shared.Responses;

namespace EquipmentStore.Core.Interfaces.Services;

public interface IAuthService
{
    Task<ApiResponse<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
    Task<ApiResponse<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default);
}