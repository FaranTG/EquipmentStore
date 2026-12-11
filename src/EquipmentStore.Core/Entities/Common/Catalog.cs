namespace EquipmentStore.Core.Entities.Common;

public abstract class Catalog : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}