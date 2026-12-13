using EquipmentStore.Api.Endpoints;
using EquipmentStore.Core.Entities;

namespace EquipmentStore.Api.Extensions;

public static class EndpointRouteExtensions
{
    public static IEndpointRouteBuilder MapApiEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapAuthEndpoints();
        app.MapUserEndpoints();
        app.MapCountryEndpoints();
        app.MapCatalogItemEndpoints<EquipmentType>("/api/equipment-types", "Equipment Types");
        app.MapCatalogItemEndpoints<EquipmentManufacturer>("/api/equipment-manufacturers", "Equipment Manufacturers");
        app.MapEquipmentEndpoints();
        app.MapFileEndpoints();

        return app;
    }
}