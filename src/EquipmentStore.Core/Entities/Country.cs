using EquipmentStore.Core.Entities.Common;

namespace EquipmentStore.Core.Entities;

public class Country : BaseEntity
{
    public required string Name { get; set; }
}