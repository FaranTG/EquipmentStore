using EquipmentStore.Shared.DTOs.CatalogItem;
using FluentValidation;

namespace EquipmentStore.Frontend.FormModels.Validators;

public class CatalogItemFormValidator(IValidator<CatalogItemSave> inner)
    : DelegatedValidator<CatalogItemFormModel, CatalogItemSave>(inner, m => m.ToRequest());