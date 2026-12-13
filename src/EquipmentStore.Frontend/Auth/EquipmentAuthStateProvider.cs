using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;
using EquipmentStore.Frontend.Services;
using EquipmentStore.Shared.DTOs.Auth;
using Microsoft.AspNetCore.Components.Authorization;

namespace EquipmentStore.Frontend.Auth;

public class EquipmentAuthStateProvider : AuthenticationStateProvider
{
    private const string AuthType = "equipment-jwt";
    private const string UserDataKey = "equipment-user-data";

    private readonly LocalStorageService _localStorage;
    private Task<AuthenticationState> _authStateTask;

    public AuthResponse? CurrentUser { get; private set; }
    public bool IsLoggedIn => CurrentUser is not null && !string.IsNullOrWhiteSpace(CurrentUser.Token);
    public bool IsInitializing { get; private set; } = true;

    public EquipmentAuthStateProvider(LocalStorageService localStorage)
    {
        _localStorage = localStorage;
        _authStateTask = CreateAuthStateTask();
    }

    public override Task<AuthenticationState> GetAuthenticationStateAsync() => _authStateTask;

    public async Task InitializeAsync()
    {
        try
        {
            string? json = await _localStorage.GetItemAsync(UserDataKey);
            if (string.IsNullOrWhiteSpace(json))
            {
                return;
            }

            AuthResponse? user = JsonSerializer.Deserialize<AuthResponse>(json);
            if (user is null || !IsTokenValid(user.Token))
            {
                await _localStorage.RemoveItemAsync(UserDataKey);
                return;
            }

            CurrentUser = user;
            _authStateTask = CreateAuthStateTask();
            NotifyAuthenticationStateChanged(_authStateTask);
        }
        finally
        {
            IsInitializing = false;
        }
    }

    public async Task SetLoginAsync(AuthResponse user)
    {
        CurrentUser = user;

        _authStateTask = CreateAuthStateTask();
        NotifyAuthenticationStateChanged(_authStateTask);

        string json = JsonSerializer.Serialize(user);
        await _localStorage.SetItemAsync(UserDataKey, json);
    }

    public async Task SetLogoutAsync()
    {
        CurrentUser = null;

        _authStateTask = CreateAuthStateTask();
        NotifyAuthenticationStateChanged(_authStateTask);

        await _localStorage.RemoveItemAsync(UserDataKey);
    }

    private Task<AuthenticationState> CreateAuthStateTask()
    {
        if (!IsLoggedIn)
        {
            return Task.FromResult(new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity())));
        }

        JwtSecurityTokenHandler handler = new();
        JwtSecurityToken jwt = handler.ReadJwtToken(CurrentUser!.Token);

        ClaimsIdentity identity = new(jwt.Claims, AuthType);
        return Task.FromResult(new AuthenticationState(new ClaimsPrincipal(identity)));
    }

    private static bool IsTokenValid(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return false;
        }

        JwtSecurityTokenHandler handler = new();
        if (!handler.CanReadToken(token))
        {
            return false;
        }

        JwtSecurityToken jwt = handler.ReadJwtToken(token);
        return jwt.ValidTo > DateTime.UtcNow;
    }
}