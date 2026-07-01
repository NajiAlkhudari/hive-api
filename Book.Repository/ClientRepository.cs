using Book.DB;
using Book.DB.Models;
using Microsoft.EntityFrameworkCore;

namespace Book.Repository;


public class ClientRepository
{
    private readonly ApplicationDbContext _context;
    public ClientRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Client>> GetAllClientsAsync()
    {
        return await _context.Clients.ToListAsync();
    }

    public async Task<Client?> GetClientByIdAsync(Guid id)
    {
        return await _context.Clients.FirstOrDefaultAsync(c => c.Id == id);
    }


    public async Task AddClientAsync(Client client)
    {
        _context.Clients.Add(client);
    }


public async Task UpdateClientAsync(Client client)
    {
        _context.Clients.Update(client);
    }

    public async Task DeleteClientAsync(Guid id)
    {
        var client = await _context.Clients.FirstOrDefaultAsync(c => c.Id == id);
        if (client != null)
        {
            _context.Clients.Remove(client);
        }
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

        public async Task<Client?> GetByPhoneNumberAsync(string phone)
    {
        return await _context.Clients
            .FirstOrDefaultAsync(c => c.PhoneNumber == phone);
    }

    
}
