using AutoMapper;
using Microsoft.EntityFrameworkCore;
using VehicleServiceBooking.Application.DTOs;
using VehicleServiceBooking.Application.Services.Interfaces;
using VehicleServiceBooking.Data.Models;
using VehicleServiceBooking.Data.Repository;

namespace VehicleServiceBooking.Application.Services;

public class AppointmentService : IAppointmentService
{
    private readonly IRepository<Appointment> _repository;
    private readonly IMapper _mapper;

    public AppointmentService(IRepository<Appointment> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<AppointmentDto>> GetAllAsync(int page, int pageSize)
    {
        IEnumerable<Appointment> appointments = await _repository.GetAllAsync(
            page, pageSize, includes: q => q.Include(a => a.ServiceType));

        return _mapper.Map<IEnumerable<AppointmentDto>>(appointments);
    }

    public async Task<AppointmentDto?> GetByIdAsync(int id)
    {
        Appointment? appointment = await _repository.GetAsync(
            predicate: a => a.Id == id, includes: q => q.Include(a => a.ServiceType));

        if (appointment == null) return null;

        return _mapper.Map<AppointmentDto>(appointment);
    }

    public async Task<AppointmentDto> CreateAsync(CreateAppointmentRequest request)
    {
        ValidateAppointment(request.VehicleVIN, request.ScheduledDate);

        bool slotTaken = await _repository.AnyAsync(a =>
            a.ServiceTypeId == request.ServiceTypeId && a.ScheduledDate == request.ScheduledDate);

        if (slotTaken)
            throw new InvalidOperationException("This slot is already booked for the selected service type.");

        Appointment? appointment = _mapper.Map<Appointment>(request);
        Appointment created = await _repository.AddAsync(appointment);

        return _mapper.Map<AppointmentDto>(created);
    }

    public async Task<AppointmentDto> UpdateAsync(int id, UpdateAppointmentRequest request)
    {
        Appointment? appointment = await _repository.GetAsync(a => a.Id == id);

        if (appointment == null) throw new KeyNotFoundException($"Appointment with ID {id} was not found.");

        ValidateAppointment(request.VehicleVIN, request.ScheduledDate);

        bool slotTaken = await _repository.AnyAsync(a =>
            a.ServiceTypeId == request.ServiceTypeId && a.ScheduledDate == request.ScheduledDate && a.Id != id);

        if (slotTaken)
            throw new InvalidOperationException("This slot is already booked for the selected service type.");

        _mapper.Map(request, appointment);
        Appointment updated = await _repository.UpdateAsync(appointment);

        return _mapper.Map<AppointmentDto>(updated);
    }

    public async Task<bool> CancelAsync(int id)
    {
        Appointment? appointment = await _repository.GetAsync(a => a.Id == id);

        if (appointment == null) return false;

        await _repository.DeleteAsync(appointment);
        return true;
    }

    private static void ValidateAppointment(string vin, DateTime scheduledDate)
    {
        if (vin.Length != 17) throw new ArgumentException("Vehicle VIN must be exactly 17 characters.");

        if (scheduledDate.DayOfWeek == DayOfWeek.Saturday || scheduledDate.DayOfWeek == DayOfWeek.Sunday)
            throw new ArgumentException("Appointments must be scheduled on a weekday.");

        if (scheduledDate.Hour < 8 || scheduledDate.Hour >= 17)
            throw new ArgumentException("Appointments must be scheduled between 08:00 and 17:00.");

        if (scheduledDate.Minute != 0 || scheduledDate.Second != 0 || scheduledDate.Millisecond != 0)
            throw new ArgumentException("Appointments must be on an exact hour.");
    }
}