using EquipmentStore.Api.Extensions;
using EquipmentStore.Core.Interfaces.Services;
using EquipmentStore.Shared.DTOs.Filter;
using EquipmentStore.Shared.DTOs.User;
using EquipmentStore.Shared.Enums;
using EquipmentStore.Shared.Responses;
using Microsoft.AspNetCore.Http.HttpResults;

namespace EquipmentStore.Api.Endpoints;

public static class UserEndpoints
{
    private const string GroupRoute = "/api/users";

    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup(GroupRoute)
            .WithTags("Users")
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.Admin)));

        group.MapGet("/", GetPagedAsync).WithValidation<PaginationFilter>();
        group.MapPatch("/{id:int}/approval", SetApprovalAsync);
        group.MapPatch("/{id:int}/role", ChangeRoleAsync);
    }

    private static async Task<Ok<ApiResponse<PagedResponse<UserInfo>>>> GetPagedAsync(
        [AsParameters] PaginationFilter filter,
        IUserService userService,
        CancellationToken ct)
    {
        ApiResponse<PagedResponse<UserInfo>> result = await userService.GetPagedAsync(filter, ct);
        return TypedResults.Ok(result);
    }

    private static async Task<Results<Ok<ApiResponse>, BadRequest<ApiResponse>>> SetApprovalAsync(
        int id,
        bool isApproved,
        IUserService userService,
        CancellationToken ct)
    {
        ApiResponse result = await userService.SetApprovalAsync(id, isApproved, ct);
        return result.ToHttpResult();
    }

    private static async Task<Results<Ok<ApiResponse>, BadRequest<ApiResponse>>> ChangeRoleAsync(
        int id,
        UserRole newRole,
        IUserService userService,
        CancellationToken ct)
    {
        ApiResponse result = await userService.ChangeRoleAsync(id, newRole, ct);
        return result.ToHttpResult();
    }
}