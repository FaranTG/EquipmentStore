using EquipmentStore.Core.Entities.Common;
using EquipmentStore.Core.Interfaces.Repositories;
using EquipmentStore.Infrastructure.Data.Context;
using EquipmentStore.Infrastructure.Data.Extensions;
using EquipmentStore.Shared.DTOs.CatalogItem;
using EquipmentStore.Shared.DTOs.Filter;
using EquipmentStore.Shared.Responses;
using Microsoft.EntityFrameworkCore;

namespace EquipmentStore.Infrastructure.Data.Repositories;

public class CatalogItemRepository<T> : ICatalogItemRepository<T> where T : CatalogItem
{
    private readonly AppDbContext _context;

    public CatalogItemRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResponse<CatalogItemInfo>> GetPagedAsync(
        PaginationFilter filter,
        CancellationToken ct = default)
    {
        IQueryable<T> query = _context.Set<T>().AsNoTracking();

        int totalCount = await query.CountAsync(ct);

        CatalogItemInfo[] items = await query
            .OrderBy(x => x.Id)
            .ApplyPagination(filter)
            .Select(x => new CatalogItemInfo
            (
                x.Id,
                x.Name,
                x.Description ?? string.Empty,
                x.CreatedAt,
                x.CreatedBy != null ? x.CreatedBy.Name : string.Empty,
                x.UpdatedAt,
                x.UpdatedBy != null ? x.UpdatedBy.Name : null
            ))
            .ToArrayAsync(ct);

        return new PagedResponse<CatalogItemInfo>(items, totalCount);
    }

    public async Task<CatalogItemLookup[]> GetLookupAsync(CancellationToken ct = default)
    {
        return await _context.Set<T>()
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => new CatalogItemLookup(x.Id, x.Name))
            .ToArrayAsync(ct);
    }

    public async Task<T?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await _context.Set<T>()
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<bool> ExistsByNameAsync(string name, int? excludeId = null, CancellationToken ct = default)
    {
        string lowerName = name.ToLower();

        IQueryable<T> query = _context.Set<T>().AsNoTracking();

        if (excludeId.HasValue)
        {
            query = query.Where(x => x.Id != excludeId.Value);
        }

        return await query.AnyAsync(x => x.Name.ToLower() == lowerName, ct);
    }

    public async Task<bool> IsInUseAsync(int id, CancellationToken ct = default)
    {
        return await _context.Set<T>()
            .AsNoTracking()
            .Where(x => x.Id == id)
            .AnyAsync(x => x.Equipments.Any(), ct);
    }

    public void Add(T entity)
    {
        _context.Set<T>().Add(entity);
    }

    public void Update(T entity)
    {
        _context.Set<T>().Update(entity);
    }

    public void Delete(T entity)
    {
        _context.Set<T>().Remove(entity);
    }
}