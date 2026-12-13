using System.Globalization;
using EquipmentStore.Shared.DTOs.Filter;

namespace EquipmentStore.Frontend.Extensions;

public static class FilterExtensions
{
    public static string ToQueryString(this PaginationFilter pagination) =>
        $"?pageNumber={pagination.PageNumber}&pageSize={pagination.PageSize}";

    public static string ToQueryString(
        this EquipmentFilter filter,
        PaginationFilter? pagination = null,
        string? catalogSearch = null)
    {
        List<string> parameters = [];

        if (pagination is not null)
        {
            parameters.Add($"pageNumber={pagination.PageNumber}");
            parameters.Add($"pageSize={pagination.PageSize}");
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            parameters.Add($"search={Uri.EscapeDataString(filter.Search.Trim())}");
        }

        if (filter.EquipmentTypeId.HasValue)
        {
            parameters.Add($"equipmentTypeId={filter.EquipmentTypeId.Value}");
        }

        if (filter.EquipmentManufacturerId.HasValue)
        {
            parameters.Add($"equipmentManufacturerId={filter.EquipmentManufacturerId.Value}");
        }

        if (filter.MinPrice.HasValue)
        {
            parameters.Add($"minPrice={filter.MinPrice.Value.ToString(CultureInfo.InvariantCulture)}");
        }

        if (filter.MaxPrice.HasValue)
        {
            parameters.Add($"maxPrice={filter.MaxPrice.Value.ToString(CultureInfo.InvariantCulture)}");
        }

        if (!string.IsNullOrWhiteSpace(catalogSearch))
        {
            parameters.Add($"catalogSearch={Uri.EscapeDataString(catalogSearch.Trim())}");
        }

        return parameters.Count > 0 ? $"?{string.Join("&", parameters)}" : string.Empty;
    }
}