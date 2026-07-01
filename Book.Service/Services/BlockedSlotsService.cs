using AutoMapper;
using Microsoft.AspNetCore.Http;
using Book.Common.Dtos;
using Book.Common.Exceptions;
using Book.DB.Models;
using Book.Repository;
using Book.Utils;

namespace Book.Service.Services;

public class BlockedSlotsService : BookBaseService
{
    private readonly BlockedSlotsRepository _repository;
    public readonly IMapper _mapper;

    public BlockedSlotsService(IHttpContextAccessor httpContextAccessor, BlockedSlotsRepository repository, IMapper mapper) : base(httpContextAccessor)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<BlockedSlotsDto>> GetAllAsync()
    {
        return _mapper.Map<List<BlockedSlotsDto>>(await _repository.GetAllBlockedSlotsAsync());
    }

// BlockedSlotsService.cs - أضف هذا
public async Task<List<BlockedSlotsDto>> GetByVendorIdAsync(Guid vendorProfileId)
{
    return _mapper.Map<List<BlockedSlotsDto>>(
        await _repository.GetBlockedSlotsByVendorIdAsync(vendorProfileId)
    );
}

    public async Task<BlockedSlotsDto> GetById(Guid id)
    {
        var res = await _repository.GetBlockedSlotsByIdAsync(id);
        if (res != null)
            return _mapper.Map<BlockedSlotsDto>(res);
        else
            throw new BaseException("BlockedSlots Not Found", 404, new ErrorResponse("BlockedSlots Not Found", 404, "BlockedSlots Not Found"));
    }

    public async Task<BlockedSlotsDto> AddAsync(CreateUpdateBlockedSlotsDto createUpdateBlockedSlotsDto)
    {
        var blockedSlots = _mapper.Map<BlockedSlots>(createUpdateBlockedSlotsDto);
        await _repository.AddBlockedSlotsAsync(blockedSlots);
        try
        {
            await _repository.SaveChangesAsync();
            return _mapper.Map<BlockedSlotsDto>(blockedSlots);
        }
        catch (Exception e)
        {
            throw new BaseException("Unhandeled Exception", 500, new ErrorResponse(e.Message, 500, e.Data));
        }
    }


    public async Task<BlockedSlotsDto> UpdateAsync(Guid id, CreateUpdateBlockedSlotsDto createUpdateBlockedSlotsDto)
    {
        var exisitingBlockedSlots = await _repository.GetBlockedSlotsByIdAsync(id);
        if (exisitingBlockedSlots != null)
        {
            _mapper.Map(createUpdateBlockedSlotsDto, exisitingBlockedSlots);

            try
            {
                await _repository.UpdateBlockedSlotsAsync(exisitingBlockedSlots);

                await _repository.SaveChangesAsync();
                return _mapper.Map<BlockedSlotsDto>(exisitingBlockedSlots);
            }
            catch (Exception e)
            {
                throw new BaseException("Unhandeled Exception", 500, new ErrorResponse(e.Message, 500, e.Data));
            }
        }
        else
        {
            throw new BaseException("BlockedSlots Not Found", 404, new ErrorResponse("BlockedSlots Not Found", 404, "BlockedSlots Not Found"));
        }
    }

    public async Task<Guid> DeleteAsync(Guid id)
    {
        try
        {
            await _repository.DeleteBlockedSlotsAsync(id);
            await _repository.SaveChangesAsync();

            return id;
        }
        catch (Exception e)
        {
            throw new BaseException("Unhandeled Exception", 500, new ErrorResponse(e.Message, 500, e.Data));
        }
    }
}
