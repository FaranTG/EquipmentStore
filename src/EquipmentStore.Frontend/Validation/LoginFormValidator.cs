using EquipmentStore.Frontend.FormModels;
using EquipmentStore.Shared.DTOs.Auth;
using FluentValidation;

namespace EquipmentStore.Frontend.Validation;

public class LoginFormValidator(IValidator<LoginRequest> inner)
    : DelegatedValidator<LoginFormModel, LoginRequest>(inner, m => m.ToRequest());