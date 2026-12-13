using EquipmentStore.Frontend.FormModels;
using EquipmentStore.Shared.DTOs.Auth;
using FluentValidation;

namespace EquipmentStore.Frontend.Validation;

public class RegisterFormValidator(IValidator<RegisterRequest> inner)
    : DelegatedValidator<RegisterFormModel, RegisterRequest>(inner, m => m.ToRequest());
