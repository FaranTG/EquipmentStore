using EquipmentStore.Shared.DTOs.Auth;

namespace EquipmentStore.Frontend.FormModels;

public class RegisterFormModel
{
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;

    public RegisterRequest ToRequest() => new(Name, Phone, Email, Password);
}