using Microsoft.AspNetCore.Mvc;
using VehicleServiceBooking.Application.DTOs;
using VehicleServiceBooking.Application.Services.Interfaces;

namespace VehicleServiceBooking.Api.Endpoints;

public static class AppointmentEndpoints
{
    public static void AddAppointmentEndpoints(this WebApplication app)
    {
        app.MapGet("/appointments",
            async ([FromQuery] int? page, [FromQuery] int? pageSize, [FromServices] IAppointmentService service) =>
            {
                if (page is null) return Results.BadRequest("Page is required.");

                if (pageSize is null) return Results.BadRequest("Page size is required.");

                if (page < 1) return Results.BadRequest("Page must be greater than 0.");

                if (pageSize < 1) return Results.BadRequest("Page size must be greater than 0.");

                IEnumerable<AppointmentDto> appointments = await service.GetAllAsync(page.Value, pageSize.Value);
                return Results.Ok(appointments);
            });

        app.MapGet("/appointments/{id:int}", async (int id, IAppointmentService service) =>
        {
            AppointmentDto? appointment = await service.GetByIdAsync(id);

            if (appointment == null) return Results.NotFound($"Appointment with ID {id} was not found.");

            return Results.Ok(appointment);
        });

        app.MapPost("/appointments", async (CreateAppointmentRequest request, IAppointmentService service) =>
        {
            try
            {
                AppointmentDto appointment = await service.CreateAsync(request);
                return Results.Created($"/appointments/{appointment.Id}", appointment);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(ex.Message);
            }
        });

        app.MapPut("/appointments/{id:int}",
            async (int id, UpdateAppointmentRequest request, IAppointmentService service) =>
            {
                try
                {
                    AppointmentDto appointment = await service.UpdateAsync(id, request);
                    return Results.Ok(appointment);
                }
                catch (KeyNotFoundException ex)
                {
                    return Results.NotFound(ex.Message);
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(ex.Message);
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(ex.Message);
                }
            });
    }
}