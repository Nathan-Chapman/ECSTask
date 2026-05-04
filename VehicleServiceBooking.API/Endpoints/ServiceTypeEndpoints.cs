using VehicleServiceBooking.Application.DTOs;
using VehicleServiceBooking.Application.Services.Interfaces;

namespace VehicleServiceBooking.Api.Endpoints;

public static class ServiceTypeEndpoints
{
    public static void AddServiceTypeEndpoints(this WebApplication app)
    {
        app.MapGet("/service-types", async (IServiceTypeService service) =>
        {
            IEnumerable<ServiceTypeDto> serviceTypes = await service.GetAllAsync();
            return Results.Ok(serviceTypes);
        });

        app.MapGet("/service-types/{id:int}", async (int id, IServiceTypeService service) =>
        {
            ServiceTypeDto? serviceType = await service.GetByIdAsync(id);

            if (serviceType == null) return Results.NotFound($"Service type with ID {id} was not found.");

            return Results.Ok(serviceType);
        });
    }
}