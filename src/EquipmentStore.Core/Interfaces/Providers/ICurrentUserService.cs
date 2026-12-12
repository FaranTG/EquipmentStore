namespace EquipmentStore.Core.Interfaces.Providers;

public interface ICurrentUserService
{
    int? UserId { get; }
}