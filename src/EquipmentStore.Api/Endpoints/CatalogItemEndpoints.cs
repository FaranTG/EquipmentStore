using EquipmentStore.Api.Extensions;
using EquipmentStore.Core.Entities.Common;
using EquipmentStore.Core.Interfaces.Services;
using EquipmentStore.Shared.DTOs.CatalogItem;
using EquipmentStore.Shared.DTOs.Filter;
using EquipmentStore.Shared.Responses;
using Microsoft.AspNetCore.Http.HttpResults;

namespace EquipmentStore.Api.Endpoints;

public static class CatalogItemEndpoints
{
    public static void MapCatalogItemEndpoints<T>(
        this IEndpointRouteBuilder app,
        string groupRoute,
        string tag) where T : CatalogItem
    {
        RouteGroupBuilder group = app.MapGroup(groupRoute)
            .WithTags(tag);

        group.MapGet("/", GetPagedAsync<T>)
            .AllowAnonymous()
            .WithValidation<PaginationFilter>();

        group.MapGet("/lookup", GetLookupAsync<T>)
            .AllowAnonymous();

        group.MapPost("/", CreateAsync<T>)
            .RequireAuthorization()
            .WithValidation<CatalogItemSave>();

        group.MapPut("/{id:int}", UpdateAsync<T>)
            .RequireAuthorization()
            .WithValidation<CatalogItemSave>();

        group.MapDelete("/{id:int}", DeleteAsync<T>)
            .RequireAuthorization();
    }

    private static async Task<Ok<ApiResponse<PagedResponse<CatalogItemInfo>>>> GetPagedAsync<T>(
        [AsParameters] PaginationFilter filter,
        ICatalogItemService<T> service,
        CancellationToken ct) where T : CatalogItem
    {
        ApiResponse<PagedResponse<CatalogItemInfo>> result = await service.GetPagedAsync(filter, ct);
        return TypedResults.Ok(result);
    }

    private static async Task<Ok<ApiResponse<CatalogItemLookup[]>>> GetLookupAsync<T>(
        ICatalogItemService<T> service,
        CancellationToken ct) where T : CatalogItem
    {
        ApiResponse<CatalogItemLookup[]> result = await service.GetLookupAsync(ct);
        return TypedResults.Ok(result);
    }

    private static async Task<Results<Ok<ApiResponse<CatalogItemInfo>>, BadRequest<ApiResponse<CatalogItemInfo>>>> CreateAsync<T>(
        CatalogItemSave request,
        ICatalogItemService<T> service,
        CancellationToken ct) where T : CatalogItem
    {
        ApiResponse<CatalogItemInfo> result = await service.CreateAsync(request, ct);
        return result.ToHttpResult();
    }

    private static async Task<Results<Ok<ApiResponse<CatalogItemInfo>>, BadRequest<ApiResponse<CatalogItemInfo>>>> UpdateAsync<T>(
        int id,
        CatalogItemSave request,
        ICatalogItemService<T> service,
        CancellationToken ct) where T : CatalogItem
    {
        ApiResponse<CatalogItemInfo> result = await service.UpdateAsync(id, request, ct);
        return result.ToHttpResult();
    }

    private static async Task<Results<Ok<ApiResponse>, BadRequest<ApiResponse>>> DeleteAsync<T>(
        int id,
        ICatalogItemService<T> service,
        CancellationToken ct) where T : CatalogItem
    {
        ApiResponse result = await service.DeleteAsync(id, ct);
        return result.ToHttpResult();
    }
}