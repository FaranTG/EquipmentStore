using EquipmentStore.Api.Extensions;
using EquipmentStore.Core.Interfaces.Services;
using EquipmentStore.Shared.DTOs.Country;
using EquipmentStore.Shared.Responses;
using Microsoft.AspNetCore.Http.HttpResults;

namespace EquipmentStore.Api.Endpoints;

public static class CountryEndpoints
{
    private const string GroupRoute = "/api/countries";

    public static void MapCountryEndpoints(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup(GroupRoute)
            .WithTags("Countries");

        group.MapGet("/", GetAllAsync)
            .AllowAnonymous();

        group.MapPost("/", CreateAsync)
            .RequireAuthorization()
            .WithValidation<CountrySave>();
    }

    private static async Task<Ok<ApiResponse<CountryInfo[]>>> GetAllAsync(
        ICountryService countryService,
        CancellationToken ct)
    {
        ApiResponse<CountryInfo[]> result = await countryService.GetAllAsync(ct);
        return TypedResults.Ok(result);
    }

    private static async Task<Results<Ok<ApiResponse<CountryInfo>>, BadRequest<ApiResponse<CountryInfo>>>> CreateAsync(
        CountrySave request,
        ICountryService countryService,
        CancellationToken ct)
    {
        ApiResponse<CountryInfo> result = await countryService.CreateAsync(request, ct);
        return result.ToHttpResult();
    }
}