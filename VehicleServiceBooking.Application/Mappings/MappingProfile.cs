using AutoMapper;
using VehicleServiceBooking.Application.DTOs;
using VehicleServiceBooking.Data.Models;

namespace VehicleServiceBooking.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<ServiceType, ServiceTypeDto>();

        CreateMap<Appointment, AppointmentDto>();

        CreateMap<CreateAppointmentRequest, Appointment>();

        CreateMap<UpdateAppointmentRequest, Appointment>();
    }
}