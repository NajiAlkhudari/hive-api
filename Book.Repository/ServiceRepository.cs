using Book.DB;
using Book.DB.Enums;
using Book.DB.Models;
using Microsoft.EntityFrameworkCore;

namespace Book.Repository;

public class ServiceRepository
{
    private readonly ApplicationDbContext _context;
    public ServiceRepository(ApplicationDbContext context)
    {
        _context = context;
    }

  

public async Task<List<Service>> GetAllServicesAsync(int pageNumber, int pageSize)
{
    return await _context.Services
      .Include(s => s.VendorProfile)
            .ThenInclude(v => v.User)
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();
}

public async Task<int> GetTotalCountByStatusAsync(ServiceStatus? status = null)
{
    if (status == null)
        return await _context.Services.CountAsync();
    else
        return await _context.Services.Where(s => s.ServiceStatus == status).CountAsync();
}

    public async Task<List<Service>> GetAllServicesPendingAsync(int pageNumber, int pageSize)
    {
        return await _context.Services
          .Include(s => s.VendorProfile)
            .ThenInclude(v => v.User)
            .Where(s => s.ServiceStatus == ServiceStatus.Pending)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }


    public async Task<List<Service>> GetAllServicesApprovedAsync(int pageNumber, int pageSize, string? serviceName = null)
{
    var query = _context.Services
        .Include(s => s.VendorProfile)
        .ThenInclude(v => v.User)
        .Where(s => s.ServiceStatus == ServiceStatus.Approved);

    if (!string.IsNullOrEmpty(serviceName))
        query = query.Where(s => s.Title.Contains(serviceName));
    

    return await query
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();
}


public async Task<List<Service>> GetAllServicesRejectedAsync(int pageNumber, int pageSize)
{
    return await _context.Services
      .Include(s => s.VendorProfile)
            .ThenInclude(v => v.User)
        .Where(s => s.ServiceStatus == ServiceStatus.Rejected)
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();
}




 public async Task<Service?> GetServiceByIdAsync(Guid id)
{
    return await _context.Services
        .Include(s => s.VendorProfile)
            .ThenInclude(v => v.User)
        .FirstOrDefaultAsync(s => s.Id == id);
}


public async Task<int> GetTotalCountAsync()
{
    return await _context.Services.CountAsync();
}

    public async Task<List<Service>> GetApprovedServicesByVendorAsync(Guid vendorProfileId)
    {
        return await _context.Services
            .Where(s => s.ServiceStatus == ServiceStatus.Approved
                        && s.VendorProfileId == vendorProfileId)
            .ToListAsync();
    }


public async Task<List<Service>> GetPendingdServicesByVendorAsync(Guid vendorProfileId)
{
    return await _context.Services
        .Where(s => s.ServiceStatus == ServiceStatus.Pending 
                    && s.VendorProfileId == vendorProfileId)
        .ToListAsync();
}


public async Task<List<Service>> GetRejectedServicesByVendorAsync(Guid vendorProfileId)
{
    return await _context.Services
        .Where(s => s.ServiceStatus == ServiceStatus.Rejected 
                    && s.VendorProfileId == vendorProfileId)
        .ToListAsync();
}


public async Task<List<Service>> GetServicesByVendorAsync(Guid vendorProfileId)
{
    return await _context.Services
        .Where(s=> s.VendorProfileId == vendorProfileId)
        .ToListAsync();
}

    public async Task AddServiceAsync(Service service)
    {
        _context.Services.Add(service);
    }

    public async Task UpdateServiceAsync(Service service)
    {
        _context.Services.Update(service);
    }
    public async Task DeleteServiceAsync(Guid id)
    {
        var service = await _context.Services.FirstOrDefaultAsync(s => s.Id == id);
        if (service != null)
        {
            _context.Services.Remove(service);
        }
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<List<Service>> SearchApprovedServicesAsync(string serviceName, string approverName)
{
    return await _context.Services
        .Include(s => s.User)
        .Where(s => s.ServiceStatus == ServiceStatus.Approved &&
                    (string.IsNullOrEmpty(serviceName) || s.Title.Contains(serviceName)) &&
                    (string.IsNullOrEmpty(approverName) || (s.User != null && s.User.FullName.Contains(approverName))))
        .ToListAsync();
}

}


