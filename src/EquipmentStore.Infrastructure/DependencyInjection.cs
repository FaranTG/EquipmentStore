using EquipmentStore.Core.Interfaces.Providers;
using EquipmentStore.Core.Interfaces.Repositories;
using EquipmentStore.Infrastructure.Data.Context;
using EquipmentStore.Infrastructure.Data.Interceptors;
using EquipmentStore.Infrastructure.Data.Repositories;
using EquipmentStore.Infrastructure.Data.Seed;
using EquipmentStore.Infrastructure.Options;
using EquipmentStore.Infrastructure.Providers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EquipmentStore.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        string webRootPath)
    {
        services
            .AddInfrastructureOptions(configuration)
            .AddDatabase(configuration)
            .AddRepositories()
            .AddProviders(webRootPath);

        services.AddScoped<DbInitializer>();

        return services;
    }

    public static async Task InitializeDatabaseAsync(this IServiceProvider services)
    {
        using IServiceScope scope = services.CreateScope();
        DbInitializer initializer = scope.ServiceProvider.GetRequiredService<DbInitializer>();
        await initializer.InitializeAsync();
    }

    private static IServiceCollection AddInfrastructureOptions(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        return services;
    }

    private static IServiceCollection AddDatabase(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Строка подключения 'DefaultConnection' не найдена.");

        services.AddScoped<AuditableEntityInterceptor>();

        services.AddDbContext<AppDbContext>((serviceProvider, options) =>
        {
            AuditableEntityInterceptor interceptor = serviceProvider.GetRequiredService<AuditableEntityInterceptor>();
            options.UseNpgsql(connectionString)
                   .AddInterceptors(interceptor);
        });

        services.AddScoped<IUnitOfWork>(serviceProvider =>
            serviceProvider.GetRequiredService<AppDbContext>());

        return services;
    }

    private static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<ICountryRepository, CountryRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IEquipmentRepository, EquipmentRepository>();
        services.AddScoped(typeof(ICatalogItemRepository<>), typeof(CatalogItemRepository<>));

        return services;
    }

    private static IServiceCollection AddProviders(
        this IServiceCollection services,
        string webRootPath)
    {
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<IJwtProvider, JwtProvider>();
        services.AddSingleton<IFileStorageService>(_ => new FileStorageService(webRootPath));

        return services;
    }
}