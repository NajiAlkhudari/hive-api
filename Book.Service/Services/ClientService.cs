using AutoMapper;
using Microsoft.AspNetCore.Http;
using Book.Common.Dtos;
using Book.Common.Exceptions;
using Book.DB.Models;
using Book.Repository;
using Book.Utils;

namespace Book.Service.Services;

public class ClientService : BookBaseService
{
    private readonly ClientRepository _repository;
    public readonly IMapper _mapper;

    public ClientService(IHttpContextAccessor httpContextAccessor, ClientRepository repository, IMapper mapper) : base(httpContextAccessor)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<ClientDto>> GetAllAsync()
    {
        return _mapper.Map<List<ClientDto>>(await _repository.GetAllClientsAsync());
    }

    public async Task<ClientDto> GetById(Guid id)
    {
        var res = await _repository.GetClientByIdAsync(id);
        if (res != null)
            return _mapper.Map<ClientDto>(res);
        else
            throw new BaseException("Client Not Found", 404, new ErrorResponse("Client Not Found", 404, "Client Not Found"));
    }

    public async Task<ClientDto> AddAsync(CreateUpdateClientDto createUpdateClientDto)
    {
        var client = _mapper.Map<Client>(createUpdateClientDto);
        await _repository.AddClientAsync(client);
        try
        {
            await _repository.SaveChangesAsync();
            return _mapper.Map<ClientDto>(client);
        }
        catch (Exception e)
        {
            throw new BaseException("Unhandeled Exception", 500, new ErrorResponse(e.Message, 500, e.Data));
        }
    }

    public async Task<ClientDto> UpdateAsync(Guid id, CreateUpdateClientDto createUpdateClientDto)
    {
        var exisitingClient = await _repository.GetClientByIdAsync(id);
        if (exisitingClient != null)
        {
            _mapper.Map(createUpdateClientDto, exisitingClient);

            try
            {
                await _repository.UpdateClientAsync(exisitingClient);

                await _repository.SaveChangesAsync();
                return _mapper.Map<ClientDto>(exisitingClient);
            }
            catch (Exception e)
            {
                throw new BaseException("Unhandeled Exception", 500, new ErrorResponse(e.Message, 500, e.Data));
            }
        }
        else
        {
            throw new BaseException("Client Not Found", 404, new ErrorResponse("Client Not Found", 404, "Client Not Found"));
        }
    }

    public async Task<Guid> DeleteAsync(Guid id)
    {
        try
        {
            await _repository.DeleteClientAsync(id);
            await _repository.SaveChangesAsync();

            return id;
        }
        catch (Exception e)
        {
            throw new BaseException("Unhandeled Exception", 500, new ErrorResponse(e.Message, 500, e.Data));
        }
    }
}
