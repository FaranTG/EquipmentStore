namespace EquipmentStore.Shared.DTOs.Filter;

public record EquipmentFilter
(
    int? EquipmentTypeId = null,

    int? EquipmentManufacturerId = null,

    decimal? MinPrice = null,

    decimal? MaxPrice = null,

    string? Search = null
);