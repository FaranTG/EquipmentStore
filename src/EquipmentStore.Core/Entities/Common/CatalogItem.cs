namespace EquipmentStore.Core.Entities.Common;

public abstract class CatalogItem : AuditableEntity
{
    public required string Name { get; set; }
    public string? Description { get; set; }

    public ICollection<Equipment> Equipments { get; set; } = [];
}