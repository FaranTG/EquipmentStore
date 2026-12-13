using System.Net;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Components;

namespace EquipmentStore.Frontend.Auth;

public class AuthorizationMessageHandler(
    EquipmentAuthStateProvider authStateProvider,
    NavigationManager navigationManager) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        if (authStateProvider.IsLoggedIn)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", authStateProvider.CurrentUser!.Token);
        }

        HttpResponseMessage response = await base.SendAsync(request, cancellationToken);

        if (response.StatusCode == HttpStatusCode.Unauthorized && authStateProvider.IsLoggedIn)
        {
            await authStateProvider.SetLogoutAsync();
            navigationManager.NavigateTo("/login");
        }

        return response;
    }
}