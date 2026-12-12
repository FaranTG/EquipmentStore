namespace EquipmentStore.Shared.DTOs.Filter;

public record PaginationFilter
(
    int PageNumber = 1,

    int PageSize = 10
);