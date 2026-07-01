using Book.DB;
using Book.DB.Models;
using Microsoft.EntityFrameworkCore;

namespace Book.Repository;


public class UserRepository
{
    private readonly ApplicationDbContext _context;
    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<User>> GetAllUsersAsync()
    {
        return await _context.Users.ToListAsync();
    }



    public async Task<User?> GetUserByIdAsync(Guid id)
    {
        return await _context.Users
        .Include(u => u.VendorProfile)
        .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task AddUserAsync(User user)
    {
        _context.Users.Add(user);

    }

    public async Task UpdateUserAsync(User user)
    {
        _context.Users.Update(user);
    }
    

    public async Task DeleteUserAsync(Guid id)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
        if (user != null)
        {
            _context.Users.Remove(user);
        }
    }
    public async Task<User?> GetByUserPhoneAsync(string phone)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Phone == phone);
    }



        public async Task<User?> GetByUserEmailAsync(string email)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
    }
    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

}
