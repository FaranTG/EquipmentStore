using EquipmentStore.Shared.DTOs.CatalogItem;

namespace EquipmentStore.Frontend.FormModels;

public class CatalogItemFormModel
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public CatalogItemSave ToRequest() => new(Name, Description);

    public static CatalogItemFormModel FromInfo(CatalogItemInfo info) => new()
    {
        Name = info.Name,
        Description = info.Description
    };
}