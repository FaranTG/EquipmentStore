namespace EquipmentStore.Shared.DTOs.Auth;

public record RegisterRequest
(
    string Name,

    string Phone,

    string Email,
    
    string Password
);