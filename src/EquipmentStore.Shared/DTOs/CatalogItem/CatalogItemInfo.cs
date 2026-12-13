namespace EquipmentStore.Shared.DTOs.CatalogItem;

public record CatalogItemInfo
(
    int Id,

    string Name,

    string? Description,

    DateTime CreatedAt,

    string CreatedBy,

    DateTime? UpdatedAt,

    string? UpdatedBy
);