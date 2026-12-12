using EquipmentStore.Shared.DTOs.Filter;
using EquipmentStore.Shared.DTOs.User;
using EquipmentStore.Shared.Enums;
using EquipmentStore.Shared.Responses;

namespace EquipmentStore.Core.Interfaces.Services;

public interface IUserService
{
    Task<ApiResponse<PagedResponse<UserInfo>>> GetPagedAsync(PaginationFilter filter, CancellationToken ct = default);
    Task<ApiResponse> SetApprovalAsync(int userId, bool isApproved, CancellationToken ct = default);
    Task<ApiResponse> ChangeRoleAsync(int userId, UserRole newRole, CancellationToken ct = default);
}