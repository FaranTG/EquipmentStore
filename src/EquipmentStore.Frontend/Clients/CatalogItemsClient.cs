using EquipmentStore.Frontend.Extensions;
using EquipmentStore.Shared.DTOs.CatalogItem;
using EquipmentStore.Shared.DTOs.Filter;
using EquipmentStore.Shared.Responses;

namespace EquipmentStore.Frontend.Clients;

public class CatalogItemsClient<T>(HttpClient httpClient, string baseUrl)
{
    public Task<ApiResponse<PagedResponse<CatalogItemInfo>>> GetPagedAsync(PaginationFilter filter) =>
        httpClient.GetAsync($"{baseUrl}{filter.ToQueryString()}")
            .ExtractApiResponse<PagedResponse<CatalogItemInfo>>();

    public Task<ApiResponse<CatalogItemLookup[]>> GetLookupAsync() =>
        httpClient.GetAsync($"{baseUrl}/lookup")
            .ExtractApiResponse<CatalogItemLookup[]>();

    public Task<ApiResponse<CatalogItemInfo>> CreateAsync(CatalogItemSave request) =>
        httpClient.PostAsJsonAsync(baseUrl, request)
            .ExtractApiResponse<CatalogItemInfo>();

    public Task<ApiResponse<CatalogItemInfo>> UpdateAsync(int id, CatalogItemSave request) =>
        httpClient.PutAsJsonAsync($"{baseUrl}/{id}", request)
            .ExtractApiResponse<CatalogItemInfo>();

    public Task<ApiResponse> DeleteAsync(int id) =>
        httpClient.DeleteAsync($"{baseUrl}/{id}")
            .ExtractApiResponse();
}