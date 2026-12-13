using EquipmentStore.Frontend.Extensions;
using EquipmentStore.Shared.DTOs.CatalogItem;
using EquipmentStore.Shared.DTOs.Equipment;
using EquipmentStore.Shared.DTOs.Filter;
using EquipmentStore.Shared.Responses;

namespace EquipmentStore.Frontend.Clients;

public class EquipmentClient(HttpClient httpClient)
{
    private const string BaseUrl = "api/equipment";

    public Task<ApiResponse<PagedResponse<EquipmentInfo>>> GetFilteredAsync(
        EquipmentFilter filter,
        PaginationFilter pagination) =>
        httpClient.GetAsync($"{BaseUrl}{filter.ToQueryString(pagination)}")
            .ExtractApiResponse<PagedResponse<EquipmentInfo>>();

    public Task<ApiResponse<EquipmentInfoById>> GetByIdAsync(int id) =>
        httpClient.GetAsync($"{BaseUrl}/{id}")
            .ExtractApiResponse<EquipmentInfoById>();

    public Task<ApiResponse<CatalogItemLookup[]>> GetAvailableTypesAsync(
        EquipmentFilter filter,
        string? catalogSearch = null) =>
        httpClient.GetAsync($"{BaseUrl}/available-types{filter.ToQueryString(catalogSearch: catalogSearch)}")
            .ExtractApiResponse<CatalogItemLookup[]>();

    public Task<ApiResponse<CatalogItemLookup[]>> GetAvailableManufacturersAsync(
        EquipmentFilter filter,
        string? catalogSearch = null) =>
        httpClient.GetAsync($"{BaseUrl}/available-manufacturers{filter.ToQueryString(catalogSearch: catalogSearch)}")
            .ExtractApiResponse<CatalogItemLookup[]>();

    public Task<ApiResponse<EquipmentInfo>> CreateAsync(EquipmentSave request) =>
        httpClient.PostAsJsonAsync(BaseUrl, request)
            .ExtractApiResponse<EquipmentInfo>();

    public Task<ApiResponse<EquipmentInfo>> UpdateAsync(int id, EquipmentSave request) =>
        httpClient.PutAsJsonAsync($"{BaseUrl}/{id}", request)
            .ExtractApiResponse<EquipmentInfo>();

    public Task<ApiResponse> DeleteAsync(int id) =>
        httpClient.DeleteAsync($"{BaseUrl}/{id}")
            .ExtractApiResponse();
}