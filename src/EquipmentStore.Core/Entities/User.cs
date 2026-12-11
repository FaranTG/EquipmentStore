using EquipmentStore.Core.Entities.Common;
using EquipmentStore.Shared.Enums;

namespace EquipmentStore.Core.Entities;

public class User : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Editor;
    public bool IsApproved { get; set; }
    public DateTime CreatedAt { get; set; }
}