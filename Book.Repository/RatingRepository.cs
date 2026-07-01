using Book.DB;
using Book.DB.Models;
using Microsoft.EntityFrameworkCore;

namespace Book.Repository;

public class RatingRepository
{
    private readonly ApplicationDbContext _context;
    public RatingRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Rating>> GetAllRatingsAsync()
    {
        return await _context.Ratings.ToListAsync();
    }

    public async Task<Rating?> GetRatingByIdAsync(Guid id)
    {
        return await _context.Ratings.FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task AddRatingAsync(Rating rating)
    {
        _context.Ratings.Add(rating);
    }

    public async Task UpdateRatingAsync(Rating rating)
    {
        _context.Ratings.Update(rating);
    }

    public async Task DeleteRatingAsync(Guid id)
    {
        var rating = await _context.Ratings.FirstOrDefaultAsync(r => r.Id == id);
        if (rating != null)
        {
            _context.Ratings.Remove(rating);
        }
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

}
