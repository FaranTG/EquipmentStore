namespace EquipmentStore.Core.Entities.Common;

public abstract class CatalogItem : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}