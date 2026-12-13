using EquipmentStore.Core.Interfaces.Providers;
using EquipmentStore.Core.Interfaces.Repositories;
using EquipmentStore.Infrastructure.Data.Context;
using EquipmentStore.Infrastructure.Data.Interceptors;
using EquipmentStore.Infrastructure.Data.Repositories;
using EquipmentStore.Infrastructure.Data.Seed;
using EquipmentStore.Infrastructure.Providers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EquipmentStore.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString,
        string webRootPath)
    {
        services.AddScoped<AuditableEntityInterceptor>();

        services.AddDbContext<AppDbContext>((serviceProvider, options) =>
        {
            AuditableEntityInterceptor interceptor = serviceProvider.GetRequiredService<AuditableEntityInterceptor>();
            options.UseNpgsql(connectionString)
                   .AddInterceptors(interceptor);
        });

        services.AddScoped<IUnitOfWork>(serviceProvider =>
            serviceProvider.GetRequiredService<AppDbContext>());

        services.AddScoped<ICountryRepository, CountryRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IEquipmentRepository, EquipmentRepository>();
        services.AddScoped(typeof(ICatalogItemRepository<>), typeof(CatalogItemRepository<>));

        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<IJwtProvider, JwtProvider>();
        services.AddSingleton<IFileStorageService>(_ => new FileStorageService(webRootPath));

        services.AddScoped<DbInitializer>();

        return services;
    }
}