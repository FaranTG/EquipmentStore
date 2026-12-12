using EquipmentStore.Core.Entities;
using EquipmentStore.Core.Entities.Common;
using EquipmentStore.Core.Interfaces.Repositories;
using EquipmentStore.Infrastructure.Data.Context;
using EquipmentStore.Infrastructure.Data.Extensions;
using EquipmentStore.Shared.DTOs.CatalogItem;
using EquipmentStore.Shared.DTOs.Equipment;
using EquipmentStore.Shared.DTOs.Filter;
using EquipmentStore.Shared.Responses;
using Microsoft.EntityFrameworkCore;

namespace EquipmentStore.Infrastructure.Data.Repositories;

public class EquipmentRepository : IEquipmentRepository
{
    private static readonly Dictionary<Type, Func<EquipmentFilter, EquipmentFilter>> FilterResetters = new()
    {
        [typeof(EquipmentType)] = f => f with { EquipmentTypeId = null },
        [typeof(EquipmentManufacturer)] = f => f with { EquipmentManufacturerId = null }
    };

    private readonly AppDbContext _context;

    public EquipmentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResponse<EquipmentInfo>> GetFilteredAsync(
        EquipmentFilter filter,
        PaginationFilter pagination,
        CancellationToken ct = default)
    {
        IQueryable<Equipment> query = ApplyFilters(_context.Equipments.AsNoTracking(), filter);

        int totalCount = await query.CountAsync(ct);

        EquipmentInfo[] items = await query
            .OrderBy(e => e.Id)
            .ApplyPagination(pagination)
            .Select(e => new EquipmentInfo
            (
                e.Id,
                e.PhotoLink,
                e.EquipmentType != null ? e.EquipmentType.Name : string.Empty,
                e.EquipmentManufacturer != null ? e.EquipmentManufacturer.Name : string.Empty,
                e.Model,
                e.SupplyCountry != null ? e.SupplyCountry.Name : string.Empty,
                e.Price,
                e.CreatedAt,
                e.CreatedBy != null ? e.CreatedBy.Name : string.Empty,
                e.UpdatedAt,
                e.UpdatedBy != null ? e.UpdatedBy.Name : null
            ))
            .ToArrayAsync(ct);

        return new PagedResponse<EquipmentInfo>(items, totalCount);
    }

    public async Task<Equipment?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await _context.Equipments
            .FirstOrDefaultAsync(e => e.Id == id, ct);
    }

    public async Task<CatalogItemLookup[]> GetAvailableCatalogItemsAsync<T>(
        EquipmentFilter filter,
        string? catalogSearch = null,
        CancellationToken ct = default) where T : CatalogItem
    {
        EquipmentFilter adjustedFilter = ResetCurrentFilter<T>(filter);
        IQueryable<Equipment> filteredEquipments = ApplyFilters(_context.Equipments.AsNoTracking(), adjustedFilter);

        IQueryable<T> query = _context.Set<T>()
            .AsNoTracking()
            .Where(c => c.Equipments.Any(e => filteredEquipments.Contains(e)));

        query = ApplyCatalogSearch(query, catalogSearch);

        return await query
            .OrderBy(c => c.Name)
            .Select(c => new CatalogItemLookup(c.Id, c.Name))
            .ToArrayAsync(ct);
    }

    public void Add(Equipment equipment)
    {
        _context.Equipments.Add(equipment);
    }

    public void Update(Equipment equipment)
    {
        _context.Equipments.Update(equipment);
    }

    public void Delete(Equipment equipment)
    {
        _context.Equipments.Remove(equipment);
    }

    private static EquipmentFilter ResetCurrentFilter<T>(EquipmentFilter filter) where T : CatalogItem =>
        FilterResetters.TryGetValue(typeof(T), out Func<EquipmentFilter, EquipmentFilter>? reset)
            ? reset(filter)
            : filter;

    private static IQueryable<T> ApplyCatalogSearch<T>(IQueryable<T> query, string? catalogSearch)
        where T : CatalogItem
    {
        if (string.IsNullOrWhiteSpace(catalogSearch))
        {
            return query;
        }

        string lowerSearch = catalogSearch.Trim().ToLower();
        return query.Where(c => c.Name.ToLower().Contains(lowerSearch));
    }

    private static IQueryable<Equipment> ApplyFilters(IQueryable<Equipment> query, EquipmentFilter filter)
    {
        if (filter.EquipmentTypeId.HasValue)
        {
            query = query.Where(e => e.EquipmentTypeId == filter.EquipmentTypeId.Value);
        }

        if (filter.EquipmentManufacturerId.HasValue)
        {
            query = query.Where(e => e.EquipmentManufacturerId == filter.EquipmentManufacturerId.Value);
        }

        if (filter.MinPrice.HasValue)
        {
            query = query.Where(e => e.Price >= filter.MinPrice.Value);
        }

        if (filter.MaxPrice.HasValue)
        {
            query = query.Where(e => e.Price <= filter.MaxPrice.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            string lowerSearch = filter.Search.Trim().ToLower();

            query = query.Where(e =>
                e.Model.ToLower().Contains(lowerSearch) ||
                (e.EquipmentType != null && e.EquipmentType.Name.ToLower().Contains(lowerSearch)) ||
                (e.EquipmentManufacturer != null && e.EquipmentManufacturer.Name.ToLower().Contains(lowerSearch)));
        }

        return query;
    }
}