using EquipmentStore.Core.Entities;

namespace EquipmentStore.Core.Interfaces.Providers;

public interface IJwtProvider
{
    string GenerateToken(User user);
}