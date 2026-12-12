using EquipmentStore.Core.Entities;
using EquipmentStore.Shared.DTOs.Filter;
using EquipmentStore.Shared.DTOs.User;
using EquipmentStore.Shared.Responses;

namespace EquipmentStore.Core.Interfaces.Repositories;

public interface IUserRepository
{
    Task<PagedResponse<UserInfo>> GetPagedAsync(PaginationFilter filter, CancellationToken ct = default);
    Task<User?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default);
    void Add(User user);
    void Update(User user);
}