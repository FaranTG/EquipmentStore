using System.Security.Claims;
using System.Text.Json;
using EquipmentStore.Shared.Enums;

namespace EquipmentStore.Shared.DTOs.Auth;

public record AuthResponse
(
    int Id,

    string Name,

    string Email,

    UserRole Role,
    
    string Token
)
{
    public string ToJson() => JsonSerializer.Serialize(this);

    public Claim[] ToClaims() =>
    [
        new(ClaimTypes.NameIdentifier, Id.ToString()),
        new(ClaimTypes.Name, Name),
        new(ClaimTypes.Email, Email),
        new(ClaimTypes.Role, Role.ToString()),
        new(nameof(Token), Token)
    ];

    public static AuthResponse? FromJson(string? json) =>
        string.IsNullOrWhiteSpace(json)
            ? null
            : JsonSerializer.Deserialize<AuthResponse>(json);
}