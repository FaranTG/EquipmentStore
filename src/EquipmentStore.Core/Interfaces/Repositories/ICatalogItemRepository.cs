using EquipmentStore.Core.Entities.Common;
using EquipmentStore.Shared.DTOs.CatalogItem;
using EquipmentStore.Shared.DTOs.Filter;
using EquipmentStore.Shared.Responses;

namespace EquipmentStore.Core.Interfaces.Repositories;

public interface ICatalogItemRepository<T> where T : CatalogItem
{
    Task<PagedResponse<CatalogItemInfo>> GetPagedAsync(PaginationFilter filter, CancellationToken ct = default);
    Task<CatalogItemLookup[]> GetLookupAsync(CancellationToken ct = default);
    Task<T?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<bool> ExistsByNameAsync(string name, int? excludeId = null, CancellationToken ct = default);
    Task<bool> IsInUseAsync(int id, CancellationToken ct = default);
    void Add(T entity);
    void Update(T entity);
    void Delete(T entity);
}