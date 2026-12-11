using EquipmentStore.Core.Entities.Common;
using EquipmentStore.Shared.Enums;

namespace EquipmentStore.Core.Entities;

public class User : BaseEntity
{
    public required string Name { get; set; }
    public required string Phone { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public UserRole Role { get; set; } = UserRole.Editor;
    public bool IsApproved { get; set; }
    public DateTime CreatedAt { get; set; }
}