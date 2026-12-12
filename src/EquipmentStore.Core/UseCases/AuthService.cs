using EquipmentStore.Core.Entities;
using EquipmentStore.Core.Interfaces.Providers;
using EquipmentStore.Core.Interfaces.Repositories;
using EquipmentStore.Core.Interfaces.Services;
using EquipmentStore.Shared.DTOs.Auth;
using EquipmentStore.Shared.Enums;
using EquipmentStore.Shared.Responses;

namespace EquipmentStore.Core.UseCases;

public class AuthService : IAuthService
{
    private const string InvalidCredentialsMessage = "Неверный Email или пароль";
    private const string DuplicateEmailMessage = "Пользователь с таким Email уже зарегистрирован";
    private const string ApprovalPendingMessage = "Ваша учетная запись ожидает подтверждения администратором";

    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtProvider _jwtProvider;
    private readonly IUnitOfWork _unitOfWork;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtProvider jwtProvider,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtProvider = jwtProvider;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse> RegisterAsync(
        RegisterRequest request,
        CancellationToken ct = default)
    {
        string normalizedEmail = NormalizeEmail(request.Email);

        if (await _userRepository.ExistsByEmailAsync(normalizedEmail, ct))
        {
            return ApiResponse.Fail(DuplicateEmailMessage);
        }

        User user = CreateUser(request, normalizedEmail);

        _userRepository.Add(user);
        await _unitOfWork.SaveChangesAsync(ct);

        return ApiResponse.Success();
    }

    public async Task<ApiResponse<AuthResponse>> LoginAsync(
        LoginRequest request,
        CancellationToken ct = default)
    {
        string normalizedEmail = NormalizeEmail(request.Email);

        User? user = await _userRepository.GetByEmailAsync(normalizedEmail, ct);
        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            return ApiResponse<AuthResponse>.Fail(InvalidCredentialsMessage);
        }

        if (!user.IsApproved)
        {
            return ApiResponse<AuthResponse>.Fail(ApprovalPendingMessage);
        }

        return ApiResponse<AuthResponse>.Success(CreateAuthResponse(user));
    }

    private User CreateUser(RegisterRequest request, string normalizedEmail) => new()
    {
        Name = request.Name.Trim(),
        Phone = request.Phone.Trim(),
        Email = normalizedEmail,
        PasswordHash = _passwordHasher.Hash(request.Password),
        Role = UserRole.Editor,
        IsApproved = false,
        CreatedAt = DateTime.UtcNow
    };

    private AuthResponse CreateAuthResponse(User user) => new
    (
        user.Id,
        user.Name,
        user.Email,
        user.Role,
        _jwtProvider.GenerateToken(user)
    );

    private static string NormalizeEmail(string email) =>
        email.Trim().ToLowerInvariant();
}