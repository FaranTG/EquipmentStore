using EquipmentStore.Shared.DTOs.Country;

namespace EquipmentStore.Frontend.FormModels;

public class CountryFormModel
{
    public string Name { get; set; } = string.Empty;

    public CountrySave ToRequest() => new(Name);
}