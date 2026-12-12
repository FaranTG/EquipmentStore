using EquipmentStore.Core.Entities.Common;
using EquipmentStore.Shared.DTOs.CatalogItem;
using EquipmentStore.Shared.DTOs.Filter;
using EquipmentStore.Shared.Responses;

namespace EquipmentStore.Core.Interfaces.Services;

public interface ICatalogItemService<T> where T : CatalogItem
{
    Task<ApiResponse<PagedResponse<CatalogItemInfo>>> GetPagedAsync(PaginationFilter filter, CancellationToken ct = default);
    Task<ApiResponse<CatalogItemLookup[]>> GetLookupAsync(CancellationToken ct = default);
    Task<ApiResponse<CatalogItemInfo>> CreateAsync(CatalogItemSave request, CancellationToken ct = default);
    Task<ApiResponse<CatalogItemInfo>> UpdateAsync(int id, CatalogItemSave request, CancellationToken ct = default);
    Task<ApiResponse> DeleteAsync(int id, CancellationToken ct = default);
}