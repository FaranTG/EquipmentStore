using EquipmentStore.Frontend.Auth;
using EquipmentStore.Frontend.Clients;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

namespace EquipmentStore.Frontend.Extensions;

public sealed class EquipmentTypeMarker;
public sealed class EquipmentManufacturerMarker;

public static class ClientsExtensions
{
    private const string ApiBaseUrlKey = "ApiBaseUrl";

    public static WebAssemblyHostBuilder AddApiClients(this WebAssemblyHostBuilder builder)
    {
        string apiBaseUrl = builder.Configuration[ApiBaseUrlKey]
            ?? throw new InvalidOperationException($"Параметр '{ApiBaseUrlKey}' не найден в конфигурации.");

        Uri baseAddress = new(apiBaseUrl);

        builder.Services.AddTransient<AuthorizationMessageHandler>();

        builder.Services.AddHttpClient<AuthClient>(client => client.BaseAddress = baseAddress);

        builder.AddAuthorizedClient<UsersClient>(baseAddress);
        builder.AddAuthorizedClient<CountriesClient>(baseAddress);
        builder.AddAuthorizedClient<EquipmentClient>(baseAddress);
        builder.AddAuthorizedClient<FilesClient>(baseAddress);

        builder.AddCatalogClient<EquipmentTypeMarker>(baseAddress, "api/equipment-types");
        builder.AddCatalogClient<EquipmentManufacturerMarker>(baseAddress, "api/equipment-manufacturers");

        return builder;
    }

    private static IHttpClientBuilder AddAuthorizedClient<TClient>(
        this WebAssemblyHostBuilder builder,
        Uri baseAddress) where TClient : class =>
        builder.Services.AddHttpClient<TClient>(client => client.BaseAddress = baseAddress)
            .AddHttpMessageHandler<AuthorizationMessageHandler>();

    private static void AddCatalogClient<TMarker>(
        this WebAssemblyHostBuilder builder,
        Uri baseAddress,
        string route)
    {
        string clientName = typeof(TMarker).Name;

        builder.Services.AddHttpClient(clientName, client => client.BaseAddress = baseAddress)
            .AddHttpMessageHandler<AuthorizationMessageHandler>();

        builder.Services.AddScoped(sp =>
        {
            HttpClient httpClient = sp.GetRequiredService<IHttpClientFactory>().CreateClient(clientName);
            return new CatalogItemsClient<TMarker>(httpClient, route);
        });
    }
}