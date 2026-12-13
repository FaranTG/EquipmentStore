using EquipmentStore.Frontend.FormModels;
using EquipmentStore.Shared.DTOs.CatalogItem;
using FluentValidation;

namespace EquipmentStore.Frontend.Validation;

public class CatalogItemFormValidator(IValidator<CatalogItemSave> inner)
    : DelegatedValidator<CatalogItemFormModel, CatalogItemSave>(inner, m => m.ToRequest());