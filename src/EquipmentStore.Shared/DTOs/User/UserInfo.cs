using EquipmentStore.Shared.Enums;

namespace EquipmentStore.Shared.DTOs.User;

public record UserInfo
(
    int Id,

    string Name,

    string Phone,

    string Email,

    UserRole Role,

    bool IsApproved,

    DateTime CreatedAt
);