using EquipmentStore.Core.Entities;
using EquipmentStore.Core.Entities.Common;
using EquipmentStore.Core.Interfaces.Services;
using EquipmentStore.Core.UseCases;
using Microsoft.Extensions.DependencyInjection;

namespace EquipmentStore.Core;

public static class DependencyInjection
{
    public static IServiceCollection AddCore(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ICountryService, CountryService>();
        services.AddScoped<IEquipmentService, EquipmentService>();

        services.AddScoped(typeof(ICatalogItemService<>), typeof(CatalogItemService<>));
        services.AddCatalogFactory<EquipmentType>((name, description) => new() { Name = name, Description = description });
        services.AddCatalogFactory<EquipmentManufacturer>((name, description) => new() { Name = name, Description = description });

        return services;
    }

    private static IServiceCollection AddCatalogFactory<T>(
        this IServiceCollection services,
        Func<string, string?, T> factory) where T : CatalogItem =>
        services.AddSingleton(_ => factory);
}