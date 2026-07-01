using AutoMapper;
using Microsoft.AspNetCore.Http;
using Book.Common.Dtos;
using Book.Common.Exceptions;
using Book.DB.Models;
using Book.Repository;
using Book.Utils;
using ServiceModel = Book.DB.Models.Service;
using Book.DB.Enums;

namespace Book.Service.Services;

public class ServiceService : BookBaseService
{
    private readonly ServiceRepository _repository;
    public readonly IMapper _mapper;

    public ServiceService(IHttpContextAccessor httpContextAccessor, ServiceRepository repository, IMapper mapper) : base(httpContextAccessor)
    {
        _repository = repository;
        _mapper = mapper;
    }


public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
}
public async Task<PagedResult<ServiceDto>> GetAllAsync(int pageNumber, int pageSize)
{
    var services = await _repository.GetAllServicesAsync(pageNumber, pageSize);
    var totalCount = await _repository.GetTotalCountAsync();

    return new PagedResult<ServiceDto>
    {
        Items = _mapper.Map<List<ServiceDto>>(services),
        TotalCount = totalCount,
        PageNumber = pageNumber,
        PageSize = pageSize
    };
}



    public async Task<List<ServiceDto>> GetApprovedServicesByVendorAsync(Guid vendorProfileId)
    {
        var services = await _repository.GetApprovedServicesByVendorAsync(vendorProfileId);
        return _mapper.Map<List<ServiceDto>>(services);
    }



    public async Task<List<ServiceDto>> GetPendingServicesByVendorAsync(Guid vendorProfileId)
    {
        var services = await _repository.GetPendingdServicesByVendorAsync(vendorProfileId);
        return _mapper.Map<List<ServiceDto>>(services);
    }


public async Task<List<ServiceDto>> GetRejectedServicesByVendorAsync(Guid vendorProfileId)
{
    var services = await _repository.GetRejectedServicesByVendorAsync(vendorProfileId);
    return _mapper.Map<List<ServiceDto>>(services);
}

public async Task<List<ServiceDto>> GetServicesByVendorAsync(Guid vendorProfileId)
{
    var services = await _repository.GetServicesByVendorAsync(vendorProfileId);
    return _mapper.Map<List<ServiceDto>>(services);
}



public async Task<PagedResult<ServiceDto>> GetAllPendingAsync(int pageNumber, int pageSize)
{
    var services = await _repository.GetAllServicesPendingAsync(pageNumber, pageSize);
    var totalCount = await _repository.GetTotalCountByStatusAsync(ServiceStatus.Pending);

    return new PagedResult<ServiceDto>
    {
        Items = _mapper.Map<List<ServiceDto>>(services),
        TotalCount = totalCount,
        PageNumber = pageNumber,
        PageSize = pageSize
    };
}


public async Task<PagedResult<ServiceDto>> GetAllApprovedAsync(int pageNumber, int pageSize, string? serviceName = null)
{
    var services = await _repository.GetAllServicesApprovedAsync(pageNumber, pageSize, serviceName);
    var totalCount = await _repository.GetTotalCountByStatusAsync(ServiceStatus.Approved);

    return new PagedResult<ServiceDto>
    {
        Items = _mapper.Map<List<ServiceDto>>(services),
        TotalCount = totalCount,
        PageNumber = pageNumber,
        PageSize = pageSize
    };
}


public async Task<PagedResult<ServiceDto>> GetAllRejectedAsync(int pageNumber, int pageSize)
{
    var services = await _repository.GetAllServicesRejectedAsync(pageNumber, pageSize);
    var totalCount = await _repository.GetTotalCountByStatusAsync(ServiceStatus.Rejected);

    return new PagedResult<ServiceDto>
    {
        Items = _mapper.Map<List<ServiceDto>>(services),
        TotalCount = totalCount,
        PageNumber = pageNumber,
        PageSize = pageSize
    };
}

    public async Task<ServiceDto> ApproveServiceAsync(Guid serviceId)
    {
        var service = await _repository.GetServiceByIdAsync(serviceId);
        if (service == null)
            throw new BaseException("Service Not Found", 404, new ErrorResponse("Service Not Found", 404, "Service Not Found"));

        service.ServiceStatus = ServiceStatus.Approved;

        try
        {
            await _repository.UpdateServiceAsync(service);
            await _repository.SaveChangesAsync();
            return _mapper.Map<ServiceDto>(service);
        }
        catch (Exception e)
        {
            throw new BaseException("Unhandled Exception", 500, new ErrorResponse(e.Message, 500, e.Data));
        }
    }





public async Task<ServiceDto> RejectedServiceAsync(Guid serviceId)
{
    var service = await _repository.GetServiceByIdAsync(serviceId);
    if (service == null)
        throw new BaseException("Service Not Found", 404, new ErrorResponse("Service Not Found", 404, "Service Not Found"));

    service.ServiceStatus = ServiceStatus.Rejected;

    try
    {
        await _repository.UpdateServiceAsync(service);
        await _repository.SaveChangesAsync();
        return _mapper.Map<ServiceDto>(service);
    }
    catch (Exception e)
    {
        throw new BaseException("Unhandled Exception", 500, new ErrorResponse(e.Message, 500, e.Data));
    }
}




    public async Task<ServiceDto> GetById(Guid id)
    {
        var res = await _repository.GetServiceByIdAsync(id);
        if (res != null)
            return _mapper.Map<ServiceDto>(res);
        else
            throw new BaseException("Service Not Found", 404, new ErrorResponse("Service Not Found", 404, "Service Not Found"));
    }

    public async Task<ServiceDto> AddAsync(CreateUpdateServiceDto createUpdateServiceDto)
    {
        var service = _mapper.Map<ServiceModel>(createUpdateServiceDto);
        await _repository.AddServiceAsync(service);
        try
        {
            await _repository.SaveChangesAsync();
            return _mapper.Map<ServiceDto>(service);
        }
        catch (Exception e)
        {
            throw new BaseException("Unhandeled Exception", 500, new ErrorResponse(e.Message, 500, e.Data));
        }
    }

    public async Task<ServiceDto> UpdateAsync(Guid id, CreateUpdateServiceDto createUpdateServiceDto)
    {
        var exisitingService = await _repository.GetServiceByIdAsync(id);
        if (exisitingService != null)
        {
            _mapper.Map(createUpdateServiceDto, exisitingService);

            try
            {
                await _repository.UpdateServiceAsync(exisitingService);

                await _repository.SaveChangesAsync();
                return _mapper.Map<ServiceDto>(exisitingService);
            }
            catch (Exception e)
            {
                throw new BaseException("Unhandeled Exception", 500, new ErrorResponse(e.Message, 500, e.Data));
            }
        }
        else
        {
            throw new BaseException("Service Not Found", 404, new ErrorResponse("Service Not Found", 404, "Service Not Found"));
        }
    }

    public async Task<Guid> DeleteAsync(Guid id)
    {
        try
        {
            await _repository.DeleteServiceAsync(id);
            await _repository.SaveChangesAsync();

            return id;
        }
        catch (Exception e)
        {
            throw new BaseException("Unhandeled Exception", 500, new ErrorResponse(e.Message, 500, e.Data));
        }
    }

    public async Task<string> UploadServiceImageAsync(Guid serviceId, IFormFile file, HttpContext httpContext)
    {
        var service = await _repository.GetServiceByIdAsync(serviceId);
        if (service == null)
            throw new BaseException("Service Not Found", 404, new ErrorResponse("Service Not Found", 404, "Service Not Found"));

        // Validate file type
        var allowedTypes = new[] { "image/jpeg", "image/png", "image/gif", "image/webp" };
        if (file == null || !allowedTypes.Contains(file.ContentType))
            throw new BaseException("Invalid file type", 400, new ErrorResponse("Only image files are allowed", 400, "Invalid file type"));

        // Generate unique filename
        var ext = Path.GetExtension(file.FileName);
        var fileName = $"{Guid.NewGuid()}{ext}";
        var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "services");
        if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);
        var filePath = Path.Combine(uploadPath, fileName);

        // Delete old image if exists
        if (!string.IsNullOrEmpty(service.ImagePath))
        {
            var oldImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", service.ImagePath.TrimStart('/'));
            if (File.Exists(oldImagePath)) File.Delete(oldImagePath);
        }

        // Save new image
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        // Update service image path
        service.ImagePath = $"/uploads/services/{fileName}";
        await _repository.UpdateServiceAsync(service);
        await _repository.SaveChangesAsync();

        // Return image URL
        var baseUrl = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}";
        return baseUrl + service.ImagePath;
    }

    public async Task<List<ServiceDto>> SearchApprovedServicesAsync(string serviceName, string approverName)
    {
        var services = await _repository.SearchApprovedServicesAsync(serviceName, approverName);
        return _mapper.Map<List<ServiceDto>>(services);
    }
}
