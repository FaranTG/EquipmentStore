using EquipmentStore.Shared.DTOs.Country;
using FluentValidation;

namespace EquipmentStore.Frontend.FormModels.Validators;

public class CountryFormValidator(IValidator<CountrySave> inner)
    : DelegatedValidator<CountryFormModel, CountrySave>(inner, m => m.ToRequest());