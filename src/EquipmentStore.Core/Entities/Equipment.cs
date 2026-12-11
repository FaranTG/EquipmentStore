using EquipmentStore.Core.Entities.Common;

namespace EquipmentStore.Core.Entities;

public class Equipment : AuditableEntity
{
    public string? PhotoLink { get; set; }

    public int EquipmentTypeId { get; set; }
    public EquipmentType? EquipmentType { get; set; }

    public int EquipmentManufacturerId { get; set; }
    public EquipmentManufacturer? EquipmentManufacturer { get; set; }

    public string Model { get; set; } = string.Empty;

    public int SupplyCountryId { get; set; }
    public Country? SupplyCountry { get; set; }

    public decimal Price { get; set; }
}