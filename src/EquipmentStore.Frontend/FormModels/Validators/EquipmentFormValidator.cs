using EquipmentStore.Shared.DTOs.Equipment;
using FluentValidation;

namespace EquipmentStore.Frontend.FormModels.Validators;

public class EquipmentFormValidator(IValidator<EquipmentSave> inner)
    : DelegatedValidator<EquipmentFormModel, EquipmentSave>(inner, m => m.ToRequest());