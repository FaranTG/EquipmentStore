using EquipmentStore.Api.Extensions;
using EquipmentStore.Core.Entities;
using EquipmentStore.Core.Entities.Common;
using EquipmentStore.Core.Interfaces.Services;
using EquipmentStore.Shared.DTOs.CatalogItem;
using EquipmentStore.Shared.DTOs.Equipment;
using EquipmentStore.Shared.DTOs.Filter;
using EquipmentStore.Shared.Responses;
using Microsoft.AspNetCore.Http.HttpResults;

namespace EquipmentStore.Api.Endpoints;

public static class EquipmentEndpoints
{
    private const string GroupRoute = "/api/equipment";

    public static void MapEquipmentEndpoints(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup(GroupRoute)
            .WithTags("Equipment");

        group.MapGet("/", GetFilteredAsync)
            .AllowAnonymous()
            .WithValidation<EquipmentFilter>()
            .WithValidation<PaginationFilter>();

        group.MapGet("/{id:int}", GetByIdAsync)
            .AllowAnonymous();

        group.MapGet("/available-types", GetAvailableCatalogItemsAsync<EquipmentType>)
            .AllowAnonymous()
            .WithValidation<EquipmentFilter>();

        group.MapGet("/available-manufacturers", GetAvailableCatalogItemsAsync<EquipmentManufacturer>)
            .AllowAnonymous()
            .WithValidation<EquipmentFilter>();

        group.MapPost("/", CreateAsync)
            .RequireAuthorization()
            .WithValidation<EquipmentSave>();

        group.MapPut("/{id:int}", UpdateAsync)
            .RequireAuthorization()
            .WithValidation<EquipmentSave>();

        group.MapDelete("/{id:int}", DeleteAsync)
            .RequireAuthorization();
    }

    private static async Task<Ok<ApiResponse<PagedResponse<EquipmentInfo>>>> GetFilteredAsync(
        [AsParameters] EquipmentFilter filter,
        [AsParameters] PaginationFilter pagination,
        IEquipmentService equipmentService,
        CancellationToken ct)
    {
        ApiResponse<PagedResponse<EquipmentInfo>> result = await equipmentService.GetFilteredAsync(filter, pagination, ct);
        return TypedResults.Ok(result);
    }

    private static async Task<Results<Ok<ApiResponse<EquipmentInfoById>>, BadRequest<ApiResponse<EquipmentInfoById>>>> GetByIdAsync(
        int id,
        IEquipmentService equipmentService,
        CancellationToken ct)
    {
        ApiResponse<EquipmentInfoById> result = await equipmentService.GetByIdAsync(id, ct);
        return result.ToHttpResult();
    }

    private static async Task<Ok<ApiResponse<CatalogItemLookup[]>>> GetAvailableCatalogItemsAsync<T>(
        [AsParameters] EquipmentFilter filter,
        string? catalogSearch,
        IEquipmentService equipmentService,
        CancellationToken ct) where T : CatalogItem
    {
        ApiResponse<CatalogItemLookup[]> result =
            await equipmentService.GetAvailableCatalogItemsAsync<T>(filter, catalogSearch, ct);

        return TypedResults.Ok(result);
    }

    private static async Task<Results<Ok<ApiResponse<EquipmentInfo>>, BadRequest<ApiResponse<EquipmentInfo>>>> CreateAsync(
        EquipmentSave request,
        IEquipmentService equipmentService,
        CancellationToken ct)
    {
        ApiResponse<EquipmentInfo> result = await equipmentService.CreateAsync(request, ct);
        return result.ToHttpResult();
    }

    private static async Task<Results<Ok<ApiResponse<EquipmentInfo>>, BadRequest<ApiResponse<EquipmentInfo>>>> UpdateAsync(
        int id,
        EquipmentSave request,
        IEquipmentService equipmentService,
        CancellationToken ct)
    {
        ApiResponse<EquipmentInfo> result = await equipmentService.UpdateAsync(id, request, ct);
        return result.ToHttpResult();
    }

    private static async Task<Results<Ok<ApiResponse>, BadRequest<ApiResponse>>> DeleteAsync(
        int id,
        IEquipmentService equipmentService,
        CancellationToken ct)
    {
        ApiResponse result = await equipmentService.DeleteAsync(id, ct);
        return result.ToHttpResult();
    }
}