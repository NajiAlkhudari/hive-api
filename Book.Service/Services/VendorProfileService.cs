using AutoMapper;
using Microsoft.AspNetCore.Http;
using Book.Common.Dtos;
using Book.Common.Exceptions;
using Book.DB.Models;
using Book.Repository;
using Book.Utils;

namespace Book.Service.Services;

public class VendorProfileService : BookBaseService
{
    private readonly VendorProfileRepository _repository;
    public readonly IMapper _mapper;

    public VendorProfileService(IHttpContextAccessor httpContextAccessor, VendorProfileRepository repository, IMapper mapper) : base(httpContextAccessor)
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
        public int PageCount => (int)Math.Ceiling((double)TotalCount / PageSize);
    }

public async Task<PagedResult<VendorProfileDto>> GetAllAsync(int pageNumber, int pageSize)
{
    var vendors = await _repository.GetAllVendorProfilesAsync(pageNumber, pageSize);
    var totalCount = await _repository.GetTotalCountAsync();

    return new PagedResult<VendorProfileDto>
    {
        Items = _mapper.Map<List<VendorProfileDto>>(vendors),
        TotalCount = totalCount,
        PageNumber = pageNumber,
        PageSize = pageSize
    };
}

    public async Task<VendorProfileDto> GetById(Guid id)
    {
        var res = await _repository.GetVendorProfileByIdAsync(id);
        if (res != null)
            return _mapper.Map<VendorProfileDto>(res);
        else
            throw new BaseException("VendorProfile Not Found", 404, new ErrorResponse("VendorProfile Not Found", 404, "VendorProfile Not Found"));
    }

    public async Task<VendorProfileDto> AddAsync(CreateUpdateVendorProfileDto createUpdateVendorProfileDto)
    {
        var vendorProfile = _mapper.Map<VendorProfile>(createUpdateVendorProfileDto);
        await _repository.AddVendorProfileAsync(vendorProfile);
        try
        {
            await _repository.SaveChangesAsync();
            return _mapper.Map<VendorProfileDto>(vendorProfile);
        }
        catch (Exception e)
        {
            throw new BaseException("Unhandeled Exception", 500, new ErrorResponse(e.Message, 500, e.Data));
        }
    }

    public async Task<VendorProfileDto> UpdateAsync(Guid id, CreateUpdateVendorProfileDto createUpdateVendorProfileDto)
    {
        var exisitingVendorProfile = await _repository.GetVendorProfileByIdAsync(id);
        if (exisitingVendorProfile != null)
        {
            _mapper.Map(createUpdateVendorProfileDto, exisitingVendorProfile);

            try
            {
                await _repository.UpdateVendorProfileAsync(exisitingVendorProfile);

                await _repository.SaveChangesAsync();
                return _mapper.Map<VendorProfileDto>(exisitingVendorProfile);
            }
            catch (Exception e)
            {
                throw new BaseException("Unhandeled Exception", 500, new ErrorResponse(e.Message, 500, e.Data));
            }
        }
        else
        {
            throw new BaseException("VendorProfile Not Found", 404, new ErrorResponse("VendorProfile Not Found", 404, "VendorProfile Not Found"));
        }
    }

    public async Task<Guid> DeleteAsync(Guid id)
    {
        try
        {
            await _repository.DeleteVendorProfileAsync(id);
            await _repository.SaveChangesAsync();

            return id;
        }
        catch (Exception e)
        {
            throw new BaseException("Unhandeled Exception", 500, new ErrorResponse(e.Message, 500, e.Data));
        }
    }
}
