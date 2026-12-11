namespace EquipmentStore.Shared.DTOs.Equipment;

public record EquipmentFilter
(
    int? EquipmentTypeId = null,

    int? EquipmentManufacturerId = null,

    decimal? MinPrice = null,

    decimal? MaxPrice = null,

    string? Search = null,

    int PageNumber = 1,

    int PageSize = 10
);