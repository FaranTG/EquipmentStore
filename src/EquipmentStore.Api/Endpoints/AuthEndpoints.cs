using EquipmentStore.Api.Extensions;
using EquipmentStore.Core.Interfaces.Services;
using EquipmentStore.Shared.DTOs.Auth;
using EquipmentStore.Shared.Responses;
using Microsoft.AspNetCore.Http.HttpResults;

namespace EquipmentStore.Api.Endpoints;

public static class AuthEndpoints
{
    private const string GroupRoute = "/api/auth";

    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup(GroupRoute)
            .WithTags("Authentication")
            .AllowAnonymous();

        group.MapPost("/register", RegisterAsync).WithValidation<RegisterRequest>();
        group.MapPost("/login", LoginAsync).WithValidation<LoginRequest>();
    }

    private static async Task<Results<Ok<ApiResponse>, BadRequest<ApiResponse>>> RegisterAsync(
        RegisterRequest request,
        IAuthService authService,
        CancellationToken ct)
    {
        ApiResponse result = await authService.RegisterAsync(request, ct);
        return result.ToHttpResult();
    }

    private static async Task<Results<Ok<ApiResponse<AuthResponse>>, BadRequest<ApiResponse<AuthResponse>>>> LoginAsync(
        LoginRequest request,
        IAuthService authService,
        CancellationToken ct)
    {
        ApiResponse<AuthResponse> result = await authService.LoginAsync(request, ct);
        return result.ToHttpResult();
    }
}