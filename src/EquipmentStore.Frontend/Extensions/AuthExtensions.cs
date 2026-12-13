using EquipmentStore.Frontend.Auth;
using EquipmentStore.Frontend.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

namespace EquipmentStore.Frontend.Extensions;

public static class AuthExtensions
{
    public static WebAssemblyHostBuilder AddEquipmentAuth(this WebAssemblyHostBuilder builder)
    {
        builder.Services
            .AddCascadingAuthenticationState()
            .AddSingleton<LocalStorageService>()
            .AddSingleton<EquipmentAuthStateProvider>()
            .AddSingleton<AuthenticationStateProvider>(
                sp => sp.GetRequiredService<EquipmentAuthStateProvider>())
            .AddAuthorizationCore();

        return builder;
    }
}