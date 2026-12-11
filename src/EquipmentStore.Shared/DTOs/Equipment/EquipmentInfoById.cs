namespace EquipmentStore.Shared.DTOs.Equipment;

public record EquipmentInfoById
(
    int Id,

    string? PhotoLink,

    int EquipmentTypeId,

    int EquipmentManufacturerId,

    string Model,

    int SupplyCountryId,
    
    decimal Price
);