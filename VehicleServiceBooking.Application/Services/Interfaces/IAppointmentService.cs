using VehicleServiceBooking.Application.DTOs;

namespace VehicleServiceBooking.Application.Services.Interfaces;

public interface IAppointmentService
{
    Task<IEnumerable<AppointmentDto>> GetAllAsync(int page, int pageSize);
    Task<AppointmentDto?> GetByIdAsync(int id);
    Task<AppointmentDto> CreateAsync(CreateAppointmentRequest request);
    Task<AppointmentDto> UpdateAsync(int id, UpdateAppointmentRequest request);
    Task<bool> CancelAsync(int id);
}