using EquipmentStore.Shared.DTOs.Filter;

namespace EquipmentStore.Infrastructure.Data.Extensions;

public static class QueryableExtensions
{
    public static IQueryable<T> ApplyPagination<T>(this IQueryable<T> query, PaginationFilter filter)
    {
        return query
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize);
    }
}