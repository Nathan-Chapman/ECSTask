using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using VehicleServiceBooking.Application.Mappings;
using VehicleServiceBooking.Application.Services;
using VehicleServiceBooking.Application.Services.Interfaces;

namespace VehicleServiceBooking.Application;

public static class ApplicationModule
{
    public static void AddApplicationModule(IServiceCollection services, ConfigurationManager builderConfiguration)
    {
        services.AddAutoMapper(cfg => cfg.AddMaps(typeof(MappingProfile).Assembly));
        services.AddScoped<IAppointmentService, AppointmentService>();
        services.AddScoped<IServiceTypeService, ServiceTypeService>();
    }
}