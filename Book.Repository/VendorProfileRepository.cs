using Book.DB;
using Book.DB.Models;
using Microsoft.EntityFrameworkCore;

namespace Book.Repository;


public class VendorProfileRepository
{
    private readonly ApplicationDbContext _context;
    public VendorProfileRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    // public async Task<List<VendorProfile>> GetAllVendorProfilesAsync()
    // {
    //     return await _context.VendorProfiles.ToListAsync();
    // }


public async Task<List<VendorProfile>> GetAllVendorProfilesAsync(int pageNumber, int pageSize)
{
    return await _context.VendorProfiles
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();
}

public async Task<int> GetTotalCountAsync()
{
    return await _context.VendorProfiles.CountAsync();
}
    public async Task<VendorProfile?> GetVendorProfileByIdAsync(Guid id)
    {
        return await _context.VendorProfiles.FirstOrDefaultAsync(v => v.Id == id);
    }

    public async Task AddVendorProfileAsync(VendorProfile vendorProfile)
    {
        _context.VendorProfiles.Add(vendorProfile);

    }

    public async Task UpdateVendorProfileAsync(VendorProfile vendorProfile)
    {
        _context.VendorProfiles.Update(vendorProfile);
    }


    public async Task DeleteVendorProfileAsync(Guid id)
    {
        var vendorProfile = await _context.VendorProfiles.FirstOrDefaultAsync(v => v.Id == id);
        if (vendorProfile != null)
        {
            _context.VendorProfiles.Remove(vendorProfile);
        }
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
