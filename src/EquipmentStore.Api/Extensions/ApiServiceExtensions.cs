using EquipmentStore.Api.Middleware;
using EquipmentStore.Api.Services;
using EquipmentStore.Core.Interfaces.Providers;
using EquipmentStore.Shared.Validators.Auth;
using FluentValidation;

namespace EquipmentStore.Api.Extensions;

public static class ApiServiceExtensions
{
    public static IServiceCollection AddApiServices(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();

        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        return services;
    }
}