using Book.DB;
using Book.DB.Models;
using Microsoft.EntityFrameworkCore;

namespace Book.Repository;

public class PasswordResetRepository
{
    private readonly ApplicationDbContext _context;

    public PasswordResetRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PasswordResetToken> CreateResetTokenAsync(Guid userId, string token, int expirationHours = 1)
    {
        var resetToken = new PasswordResetToken
        {
            UserId = userId,
            Token = token,
            ExpiresAt = DateTime.UtcNow.AddHours(expirationHours),
            IsUsed = false
        };

        _context.PasswordResetTokens.Add(resetToken);
        await _context.SaveChangesAsync();

        return resetToken;
    }

    public async Task<PasswordResetToken?> GetValidTokenAsync(string token)
    {
        return await _context.PasswordResetTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => 
                t.Token == token && 
                !t.IsUsed && 
                t.ExpiresAt > DateTime.UtcNow
            );
    }

    public async Task MarkTokenAsUsedAsync(Guid tokenId)
    {
        var token = await _context.PasswordResetTokens.FirstOrDefaultAsync(t => t.Id == tokenId);
        if (token != null)
        {
            token.IsUsed = true;
            token.UsedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task InvalidateAllUserTokensAsync(Guid userId)
    {
        var tokens = await _context.PasswordResetTokens
            .Where(t => t.UserId == userId && !t.IsUsed)
            .ToListAsync();

        foreach (var token in tokens)
        {
            token.IsUsed = true;
            token.UsedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
    }

    public async Task CleanupExpiredTokensAsync()
    {
        var expiredTokens = await _context.PasswordResetTokens
            .Where(t => t.ExpiresAt < DateTime.UtcNow && !t.IsUsed)
            .ToListAsync();

        _context.PasswordResetTokens.RemoveRange(expiredTokens);
        await _context.SaveChangesAsync();
    }
}
