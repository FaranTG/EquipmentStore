using EquipmentStore.Shared.DTOs.Auth;
using FluentValidation;

namespace EquipmentStore.Frontend.FormModels.Validators;

public class LoginFormValidator(IValidator<LoginRequest> inner)
    : DelegatedValidator<LoginFormModel, LoginRequest>(inner, m => m.ToRequest());