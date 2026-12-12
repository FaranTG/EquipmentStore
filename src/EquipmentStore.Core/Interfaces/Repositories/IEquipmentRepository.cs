using EquipmentStore.Core.Entities;
using EquipmentStore.Core.Entities.Common;
using EquipmentStore.Shared.DTOs.CatalogItem;
using EquipmentStore.Shared.DTOs.Equipment;
using EquipmentStore.Shared.DTOs.Filter;
using EquipmentStore.Shared.Responses;

namespace EquipmentStore.Core.Interfaces.Repositories;

public interface IEquipmentRepository
{
    Task<PagedResponse<EquipmentInfo>> GetFilteredAsync(
        EquipmentFilter filter,
        PaginationFilter pagination,
        CancellationToken ct = default);

    Task<Equipment?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<CatalogItemLookup[]> GetAvailableCatalogItemsAsync<T>(
        EquipmentFilter filter,
        string? catalogSearch = null,
        CancellationToken ct = default) where T : CatalogItem;

    void Add(Equipment equipment);
    void Update(Equipment equipment);
    void Delete(Equipment equipment);
}