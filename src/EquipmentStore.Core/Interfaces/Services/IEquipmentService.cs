using EquipmentStore.Core.Entities.Common;
using EquipmentStore.Shared.DTOs.CatalogItem;
using EquipmentStore.Shared.DTOs.Equipment;
using EquipmentStore.Shared.DTOs.Filter;
using EquipmentStore.Shared.Responses;

namespace EquipmentStore.Core.Interfaces.Services;

public interface IEquipmentService
{
    Task<ApiResponse<PagedResponse<EquipmentInfo>>> GetFilteredAsync(
        EquipmentFilter filter,
        PaginationFilter pagination,
        CancellationToken ct = default);

    Task<ApiResponse<EquipmentInfoById>> GetByIdAsync(int id, CancellationToken ct = default);

    Task<ApiResponse<CatalogItemLookup[]>> GetAvailableCatalogItemsAsync<T>(
        EquipmentFilter filter,
        string? catalogSearch = null,
        CancellationToken ct = default) where T : CatalogItem;

    Task<ApiResponse<EquipmentInfo>> CreateAsync(EquipmentSave request, CancellationToken ct = default);
    Task<ApiResponse<EquipmentInfo>> UpdateAsync(int id, EquipmentSave request, CancellationToken ct = default);
    Task<ApiResponse> DeleteAsync(int id, CancellationToken ct = default);
}