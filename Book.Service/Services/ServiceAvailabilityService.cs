using AutoMapper;
using Microsoft.AspNetCore.Http;
using Book.Common.Dtos;
using Book.Common.Exceptions;
using Book.DB.Models;
using Book.Repository;
using Book.Utils;

namespace Book.Service.Services;

public class ServiceAvailabilityService : BookBaseService
{
    private readonly serviceAvailabilityRepository _repository;
    public readonly IMapper _mapper;

    public ServiceAvailabilityService(IHttpContextAccessor httpContextAccessor, serviceAvailabilityRepository repository, IMapper mapper) : base(httpContextAccessor)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<ServiceAvailabilityDto>> GetAllAsync()
    {
        return _mapper.Map<List<ServiceAvailabilityDto>>(await _repository.GetAllServiceAvailabilitiesAsync());
    }
    public async Task<List<ServiceAvailabilityDto>> GetByServiceIdAsync(Guid serviceId)
{
    return _mapper.Map<List<ServiceAvailabilityDto>>(
        await _repository.GetServiceAvailabilitiesByServiceIdAsync(serviceId)
    );
}


    public async Task<ServiceAvailabilityDto> GetById(Guid id)
    {
        var res = await _repository.GetServiceAvailabilityByIdAsync(id);
        if (res != null)
            return _mapper.Map<ServiceAvailabilityDto>(res);
        else
            throw new BaseException("ServiceAvailability Not Found", 404, new ErrorResponse("ServiceAvailability Not Found", 404, "ServiceAvailability Not Found"));
    }



    // public async Task<ServiceAvailabilityDto> AddAsync(CreateUpdateServiceAvailabilityDto createUpdateServiceAvailabilityDto)
    // {
    //     var serviceAvailability = _mapper.Map<ServiceAvailability>(createUpdateServiceAvailabilityDto);
    //     await _repository.AddServiceAvailabilityAsync(serviceAvailability);
    //     try
    //     {
    //         await _repository.SaveChangesAsync();
    //         return _mapper.Map<ServiceAvailabilityDto>(serviceAvailability);
    //     }
    //     catch (Exception e)
    //     {
    //         throw new BaseException("Unhandeled Exception", 500, new ErrorResponse(e.Message, 500, e.Data));
    //     }
    // }




public async Task<ServiceAvailabilityDto> AddAsync(CreateUpdateServiceAvailabilityDto dto)
{
    var existing = (await _repository.GetAllServiceAvailabilitiesAsync())
                   .FirstOrDefault(x => x.ServiceId == dto.ServiceId && x.DayOfWeek == dto.DayOfWeek);

    if (existing != null)
        throw new BaseException("This day already exists for the service.", 400, 
            new ErrorResponse("Duplicate Day", 400, "Cannot add same day again"));

    var serviceAvailability = _mapper.Map<ServiceAvailability>(dto);
    await _repository.AddServiceAvailabilityAsync(serviceAvailability);
    await _repository.SaveChangesAsync();
    return _mapper.Map<ServiceAvailabilityDto>(serviceAvailability);
}


    public async Task<ServiceAvailabilityDto> UpdateAsync(Guid id, CreateUpdateServiceAvailabilityDto createUpdateServiceAvailabilityDto)
    {
        var exisitingServiceAvailability = await _repository.GetServiceAvailabilityByIdAsync(id);
        if (exisitingServiceAvailability != null)
        {
            _mapper.Map(createUpdateServiceAvailabilityDto, exisitingServiceAvailability);

            try
            {
                await _repository.UpdateServiceAvailabilityAsync(exisitingServiceAvailability);

                await _repository.SaveChangesAsync();
                return _mapper.Map<ServiceAvailabilityDto>(exisitingServiceAvailability);
            }
            catch (Exception e)
            {
                throw new BaseException("Unhandeled Exception", 500, new ErrorResponse(e.Message, 500, e.Data));
            }
        }
        else
        {
            throw new BaseException("ServiceAvailability Not Found", 404, new ErrorResponse("ServiceAvailability Not Found", 404, "ServiceAvailability Not Found"));
        }
    }

    public async Task<Guid> DeleteAsync(Guid id)
    {
        try
        {
            await _repository.DeleteServiceAvailabilityAsync(id);
            await _repository.SaveChangesAsync();

            return id;
        }
        catch (Exception e)
        {
            throw new BaseException("Unhandeled Exception", 500, new ErrorResponse(e.Message, 500, e.Data));
        }
    }
}
