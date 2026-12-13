using EquipmentStore.Frontend.FormModels;
using EquipmentStore.Shared.DTOs.Equipment;
using FluentValidation;

namespace EquipmentStore.Frontend.Validation;

public class EquipmentFormValidator(IValidator<EquipmentSave> inner)
    : DelegatedValidator<EquipmentFormModel, EquipmentSave>(inner, m => m.ToRequest());