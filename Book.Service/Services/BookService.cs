using AutoMapper;
using Microsoft.AspNetCore.Http;
using Book.Common.Dtos;
using Book.Common.Exceptions;
using Book.DB.Models;
using Book.Repository;
using Book.Utils;

namespace Book.Service.Services;

public class BookService : BookBaseService
{
    private readonly BoookRepository _repository;
    private readonly ClientRepository _clientRepository;
    public readonly IMapper _mapper;

    public BookService(
        IHttpContextAccessor httpContextAccessor,
        BoookRepository repository,
        ClientRepository clientRepository,
        IMapper mapper) : base(httpContextAccessor)
    {
        _repository = repository;
        _mapper = mapper;
        _clientRepository = clientRepository;
    }

    public async Task<List<BookDto>> GetAllAsync()
    {
        return _mapper.Map<List<BookDto>>(await _repository.GetAllBoooksAsync());
    }

    public async Task<BookDto> GetById(Guid id)
    {
        var res = await _repository.GetBoookByIdAsync(id);
        if (res != null)
            return _mapper.Map<BookDto>(res);
        else
            throw new BaseException("Book Not Found", 404,
                new ErrorResponse("Book Not Found", 404, "Book Not Found"));
    }

  public async Task<BookDto> AddAsync(
    CreateUpdateBookDto createUpdateBookDto,
    string clientPhoneNumber,
    string clientName = "Guest")
{
    // 1. تحقق أو أنشئ العميل
    var client = await _clientRepository.GetByPhoneNumberAsync(clientPhoneNumber);
    if (client == null)
    {
        client = new Client
        {
            PhoneNumber = clientPhoneNumber,
            Name = clientName
        };
        await _clientRepository.AddClientAsync(client);
        await _clientRepository.SaveChangesAsync();
    }

    // 2. إنشاء الحجز وربطه بالعميل
    var book = _mapper.Map<Boook>(createUpdateBookDto);
    book.ClientId = client.Id;

    await _repository.AddBoookAsync(book);

    try
    {
        await _repository.SaveChangesAsync();
        return _mapper.Map<BookDto>(book);
    }
    catch (Exception e)
    {
        throw new BaseException("Unhandeled Exception", 500,
            new ErrorResponse(e.Message, 500, e.Data));
    }
}


    public async Task<BookDto> UpdateAsync(Guid id, CreateUpdateBookDto createUpdateBookDto)
    {
        var exisitingBook = await _repository.GetBoookByIdAsync(id);
        if (exisitingBook != null)
        {
            _mapper.Map(createUpdateBookDto, exisitingBook);
            try
            {
                await _repository.UpdateBoookAsync(exisitingBook);
                await _repository.SaveChangesAsync();
                return _mapper.Map<BookDto>(exisitingBook);
            }
            catch (Exception e)
            {
                throw new BaseException("Unhandeled Exception", 500,
                    new ErrorResponse(e.Message, 500, e.Data));
            }
        }
        else
        {
            throw new BaseException("Book Not Found", 404,
                new ErrorResponse("Book Not Found", 404, "Book Not Found"));
        }
    }

    public async Task<Guid> DeleteAsync(Guid id)
    {
        try
        {
            await _repository.DeleteBoookAsync(id);
            await _repository.SaveChangesAsync();
            return id;
        }
        catch (Exception e)
        {
            throw new BaseException("Unhandeled Exception", 500,
                new ErrorResponse(e.Message, 500, e.Data));
        }
    }

    public async Task<int> GetApprovedServicesCountAsync()
        => await _repository.GetApprovedServicesCountAsync();

    public async Task<int> GetActiveVendorsCountAsync()
        => await _repository.GetActiveVendorsCountAsync();

    public async Task<int> GetSuccessfulBookingsCountAsync()
        => await _repository.GetSuccessfulBookingsCountAsync();

    public async Task<List<ServiceBookingCountDto>> GetBookingsCountPerServiceAsync()
        => await _repository.GetBookingsCountPerServiceAsync();

    public async Task<StatisticsDto> GetStatisticsAsync()
    {
        return new StatisticsDto
        {
            ApprovedServicesCount   = await _repository.GetApprovedServicesCountAsync(),
            ActiveVendorsCount      = await _repository.GetActiveVendorsCountAsync(),
            SuccessfulBookingsCount = await _repository.GetSuccessfulBookingsCountAsync()
        };
    }
}