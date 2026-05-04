using AutoMapper;
using VehicleServiceBooking.Application.DTOs;
using VehicleServiceBooking.Application.Services.Interfaces;
using VehicleServiceBooking.Data.Models;
using VehicleServiceBooking.Data.Repository;

namespace VehicleServiceBooking.Application.Services;

public class ServiceTypeService : IServiceTypeService
{
    private readonly IRepository<ServiceType> _repository;
    private readonly IMapper _mapper;

    public ServiceTypeService(IRepository<ServiceType> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ServiceTypeDto>> GetAllAsync()
    {
        IEnumerable<ServiceType> serviceTypes = await _repository.GetAllAsync(page: 1, pageSize: 100);
        return _mapper.Map<IEnumerable<ServiceTypeDto>>(serviceTypes);
    }

    public async Task<ServiceTypeDto?> GetByIdAsync(int id)
    {
        ServiceType? serviceType = await _repository.GetAsync(st => st.Id == id);

        if (serviceType == null) return null;

        return _mapper.Map<ServiceTypeDto>(serviceType);
    }
}