namespace EquipmentStore.Shared.DTOs.Equipment;

public record EquipmentSave
(
    string? PhotoLink,

    int EquipmentTypeId,

    int EquipmentManufacturerId,

    string Model,

    int SupplyCountryId,
    
    decimal Price
);