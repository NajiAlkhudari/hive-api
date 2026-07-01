using AutoMapper;
using Microsoft.AspNetCore.Http;
using Book.Common.Dtos;
using Book.Common.Exceptions;
using Book.DB.Models;
using Book.Repository;
using Book.Utils;

namespace Book.Service.Services;

public class RatingService : BookBaseService
{
    private readonly RatingRepository _repository;
    public readonly IMapper _mapper;

    public RatingService(IHttpContextAccessor httpContextAccessor, RatingRepository repository, IMapper mapper) : base(httpContextAccessor)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<RatingDto>> GetAllAsync()
    {
        return _mapper.Map<List<RatingDto>>(await _repository.GetAllRatingsAsync());
    }

    public async Task<RatingDto> GetById(Guid id)
    {
        var res = await _repository.GetRatingByIdAsync(id);
        if (res != null)
            return _mapper.Map<RatingDto>(res);
        else
            throw new BaseException("Rating Not Found", 404, new ErrorResponse("Rating Not Found", 404, "Rating Not Found"));
    }

    public async Task<RatingDto> AddAsync(CreateUpdateRatingDto createUpdateRatingDto)
    {
        var rating = _mapper.Map<Rating>(createUpdateRatingDto);
        await _repository.AddRatingAsync(rating);
        try
        {
            await _repository.SaveChangesAsync();
            return _mapper.Map<RatingDto>(rating);
        }
        catch (Exception e)
        {
            throw new BaseException("Unhandeled Exception", 500, new ErrorResponse(e.Message, 500, e.Data));
        }
    }

    public async Task<RatingDto> UpdateAsync(Guid id, CreateUpdateRatingDto createUpdateRatingDto)
    {
        var exisitingRating = await _repository.GetRatingByIdAsync(id);
        if (exisitingRating != null)
        {
            _mapper.Map(createUpdateRatingDto, exisitingRating);

            try
            {
                await _repository.UpdateRatingAsync(exisitingRating);

                await _repository.SaveChangesAsync();
                return _mapper.Map<RatingDto>(exisitingRating);
            }
            catch (Exception e)
            {
                throw new BaseException("Unhandeled Exception", 500, new ErrorResponse(e.Message, 500, e.Data));
            }
        }
        else
        {
            throw new BaseException("Rating Not Found", 404, new ErrorResponse("Rating Not Found", 404, "Rating Not Found"));
        }
    }

    public async Task<Guid> DeleteAsync(Guid id)
    {
        try
        {
            await _repository.DeleteRatingAsync(id);
            await _repository.SaveChangesAsync();

            return id;
        }
        catch (Exception e)
        {
            throw new BaseException("Unhandeled Exception", 500, new ErrorResponse(e.Message, 500, e.Data));
        }
    }
}
