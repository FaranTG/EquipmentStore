using EquipmentStore.Shared.DTOs.Auth;
using FluentValidation;

namespace EquipmentStore.Frontend.FormModels.Validators;

public class RegisterFormValidator(IValidator<RegisterRequest> inner)
    : DelegatedValidator<RegisterFormModel, RegisterRequest>(inner, m => m.ToRequest());
