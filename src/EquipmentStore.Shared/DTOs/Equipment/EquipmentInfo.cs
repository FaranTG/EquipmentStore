namespace EquipmentStore.Shared.DTOs.Equipment;

public record EquipmentInfo
(
    int Id,

    string? PhotoLink,

    string EquipmentType,

    string EquipmentManufacturer,

    string Model,

    string SupplyCountry,

    decimal Price,

    DateTime CreatedAt,

    string CreatedBy,

    DateTime? UpdatedAt,
    
    string? UpdatedBy
);