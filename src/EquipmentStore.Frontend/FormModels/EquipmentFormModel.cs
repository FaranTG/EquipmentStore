using EquipmentStore.Shared.DTOs.Equipment;

namespace EquipmentStore.Frontend.FormModels;

public class EquipmentFormModel
{
    public string? PhotoLink { get; set; }
    public int EquipmentTypeId { get; set; }
    public int EquipmentManufacturerId { get; set; }
    public string Model { get; set; } = string.Empty;
    public int SupplyCountryId { get; set; }
    public decimal? Price { get; set; }

    public EquipmentSave ToRequest() => new(
        PhotoLink,
        EquipmentTypeId,
        EquipmentManufacturerId,
        Model,
        SupplyCountryId,
        Price ?? 0);

    public static EquipmentFormModel FromInfo(EquipmentInfoById info) => new()
    {
        PhotoLink = info.PhotoLink,
        EquipmentTypeId = info.EquipmentTypeId,
        EquipmentManufacturerId = info.EquipmentManufacturerId,
        Model = info.Model,
        SupplyCountryId = info.SupplyCountryId,
        Price = info.Price
    };
}