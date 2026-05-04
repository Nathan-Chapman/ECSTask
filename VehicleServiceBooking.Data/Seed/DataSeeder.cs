using Microsoft.EntityFrameworkCore;
using VehicleServiceBooking.Data.DbContexts;
using VehicleServiceBooking.Data.Models;

namespace VehicleServiceBooking.Data.Seed;

public static class DataSeeder
{
    public static async Task SeedAsync(DataContext context)
    {

        //TODO: Add your data seeds here
        if (!context.ServiceTypes.Any())
        {
            context.ServiceTypes.AddRange(
                new ServiceType("Oil Change", "Full synthetic oil change with filter replacement.", 30),
                new ServiceType("MOT Test", "Standard MOT inspection for vehicles over 3 years old.", 60),
                new ServiceType("Full Service", "Comprehensive vehicle service including all fluid checks, filters, and safety inspection.", 120),
                new ServiceType("Tyre Replacement", "Single tyre removal, replacement, and balancing.", 45)
            );
        }

        await context.SaveChangesAsync();
    }
}
