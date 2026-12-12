using EquipmentStore.Core.Entities;
using EquipmentStore.Core.Interfaces.Providers;
using EquipmentStore.Core.Interfaces.Repositories;
using EquipmentStore.Core.Interfaces.Services;
using EquipmentStore.Shared.DTOs.Filter;
using EquipmentStore.Shared.DTOs.User;
using EquipmentStore.Shared.Enums;
using EquipmentStore.Shared.Responses;

namespace EquipmentStore.Core.UseCases;

public class UserService : IUserService
{
    private const string UserNotFoundMessage = "Пользователь не найден";
    private const string CannotModifySelfMessage = "Нельзя изменять параметры собственной учетной записи";

    private readonly IUserRepository _userRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;

    public UserService(
        IUserRepository userRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<PagedResponse<UserInfo>>> GetPagedAsync(
        PaginationFilter filter,
        CancellationToken ct = default)
    {
        PagedResponse<UserInfo> result = await _userRepository.GetPagedAsync(filter, ct);
        return ApiResponse<PagedResponse<UserInfo>>.Success(result);
    }

    public Task<ApiResponse> SetApprovalAsync(
        int userId,
        bool isApproved,
        CancellationToken ct = default) =>
        UpdateUserAsync(userId, user => user.IsApproved != isApproved, user => user.IsApproved = isApproved, ct);

    public Task<ApiResponse> ChangeRoleAsync(
        int userId,
        UserRole newRole,
        CancellationToken ct = default) =>
        UpdateUserAsync(userId, user => user.Role != newRole, user => user.Role = newRole, ct);

    private async Task<ApiResponse> UpdateUserAsync(
        int userId,
        Func<User, bool> shouldUpdate,
        Action<User> applyUpdate,
        CancellationToken ct)
    {
        if (_currentUserService.UserId == userId)
        {
            return ApiResponse.Fail(CannotModifySelfMessage);
        }

        User? user = await _userRepository.GetByIdAsync(userId, ct);
        if (user is null)
        {
            return ApiResponse.Fail(UserNotFoundMessage);
        }

        if (!shouldUpdate(user))
        {
            return ApiResponse.Success();
        }

        applyUpdate(user);

        _userRepository.Update(user);
        await _unitOfWork.SaveChangesAsync(ct);

        return ApiResponse.Success();
    }
}