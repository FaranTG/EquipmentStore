using EquipmentStore.Frontend.FormModels;
using EquipmentStore.Shared.DTOs.Country;
using FluentValidation;

namespace EquipmentStore.Frontend.Validation;

public class CountryFormValidator(IValidator<CountrySave> inner)
    : DelegatedValidator<CountryFormModel, CountrySave>(inner, m => m.ToRequest());