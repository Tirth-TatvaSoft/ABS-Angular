using AppointmentBookingSystemCore.Models;
using AppointmentBookingSystemRepository.Interface;
using Microsoft.EntityFrameworkCore;

namespace AppointmentBookingSystemRepository.Implementation;

public class ProviderRepo : IProviderRepo
{
    private readonly AppointmentBookingSystemDbContext _context;
    public ProviderRepo(AppointmentBookingSystemDbContext context)
    {
        _context = context;
    }

    public async Task DeleteProvider(int providerId)
    {
        Users userDb = await _context.Users.FirstOrDefaultAsync(user => user.UserId == providerId);
        userDb.IsDeleted = true;
        userDb.ModifiedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

    }

    public async Task EditProvider(Users providerDb)
    {
        _context.Users.Update(providerDb);
        await _context.SaveChangesAsync();
    }
    public async Task<ProviderAvailability> GetProviderAvaibility(int providerId)
    {
        return await _context.ProviderAvailabilities.FirstOrDefaultAsync(provider => provider.ProviderId == providerId && !provider.IsDeleted);
    }

    public async Task<int> AddProviderAvailibility(ProviderAvailability providerAvailabilityDb)
    {
        await _context.AddAsync(providerAvailabilityDb);
        await _context.SaveChangesAsync();
        return providerAvailabilityDb.AvailabilityId;
    }
    public async Task UpdateProviderAvaibility(ProviderAvailability providerAvailabilityDb)
    {
        _context.Update(providerAvailabilityDb);
        await _context.SaveChangesAsync();
    }
    public async Task DeleteProviderRecurringMapping(int availabilityId)
    {
        IEnumerable<WorkingDayMapping> workingDayMappings = _context.WorkingDayMappings.Where(map => map.ProviderAvailabilityId == availabilityId);
        _context.WorkingDayMappings.RemoveRange(workingDayMappings);
        await _context.SaveChangesAsync();
    }

    public async Task AddRecurringDaysMapping(List<WorkingDayMapping> workingDayMappingDb)
    {
        await _context.WorkingDayMappings.AddRangeAsync(workingDayMappingDb);
        await _context.SaveChangesAsync();
    }

    public async Task<Users> GetProviderById(int providerId)
    {
        return await _context.Users
    .Include(a => a.ProviderServiceMappings.Where(psm => !psm.IsDeleted))
    .Include(b => b.ProviderAvailabilities)
    .ThenInclude(ba => ba.WorkingDayMappings)
    .FirstOrDefaultAsync(user => user.UserId == providerId);

    }

    public async Task<(List<Users>, int)> GetProviders(int pageNo, int pageSize, string search, string sortColumn, string currOrder, int serviceId)
    {
        int count = 0;
        search ??= "";
        List<Users> dbuser;
        if (serviceId != 0)
        {
            dbuser = await _context.Users
            .Include(a => a.ProviderServiceMappings.Where(psm => !psm.IsDeleted))
            .Include(b => b.ProviderAvailabilities)
            .Where(user => !user.IsDeleted
             && user.Role == "Service Provider"
              && user.ProviderServiceMappings.Any(psm => psm.ServiceId == serviceId)
               && (user.Email.ToLower().Contains(search.ToLower()) || user.Name.ToLower().Contains(search.ToLower()) || user.PhoneNo.ToLower().Contains(search.ToLower()))).ToListAsync();
        }
        else
        {
            dbuser = await _context.Users
            .Include(b => b.ProviderAvailabilities)
            .Where(user => !user.IsDeleted
            && user.Role == "Service Provider"
            && (
                user.Email.ToLower().Contains(search.ToLower())
                || user.Name.ToLower().Contains(search.ToLower())
                || user.PhoneNo.ToLower().Contains(search.ToLower()
            ))).ToListAsync();
        }
        if (dbuser != null)
        {
            // apply Sorting
            switch (sortColumn)
            {
                case "PhoneNo":
                    dbuser = (currOrder == "desc") ? dbuser.OrderByDescending(a => a.PhoneNo).ToList() : dbuser.OrderBy(a => a.PhoneNo).ToList();
                    break;
                case "Email":
                    dbuser = (currOrder == "desc") ? dbuser.OrderByDescending(a => a.Email).ToList() : dbuser.OrderBy(a => a.Email).ToList();
                    break;
                default:
                    dbuser = (currOrder == "desc") ? dbuser.OrderByDescending(a => a.Name).ToList() : dbuser.OrderBy(a => a.Name).ToList();
                    break;
            }
            count = dbuser.Count();
            if (pageSize != 0)
            {
                dbuser = dbuser.Skip(pageNo * pageSize).Take(pageSize).ToList();
            }
        }
        return (dbuser, count);
    }

    public async Task UpdateProviderSubscribe(List<ProviderServiceMapping> mappings, int providerId)
    {
        _context.ProviderServiceMappings.RemoveRange(
            await _context.ProviderServiceMappings
                .Where(map => !map.IsDeleted && map.ProviderId == providerId)
                .ToListAsync()
        );
        await _context.AddRangeAsync(mappings);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Appointments>> GetPendingAppointments(int providerId)
    {
        List<Appointments> appointments = await _context.Appointments.Where(app => !app.IsDeleted && app.ProviderId == providerId && app.Status == "Pending").ToListAsync();
        return appointments;
    }

    public async Task<bool> IsBookedForService(int serviceId)
    {
        List<Appointments> appointments = await _context.Appointments.Where(app => !app.IsDeleted && app.ServiceId == serviceId && app.Status == "Pending").ToListAsync();
        return appointments.Count != 0;
    }

    public async Task<bool> IsDeletable(int providerId)
    {
        List<Appointments> appointments = await _context.Appointments.Where(app => !app.IsDeleted && app.ProviderId == providerId && app.Status == "Pending").ToListAsync();
        return appointments.Count == 0;
    }

    public async Task DeleteProviderServiceMapping(int providerId)
    {
        List<ProviderServiceMapping> mappings = await _context.ProviderServiceMappings.Where(map => !map.IsDeleted &&
        map.ProviderId == providerId).ToListAsync();
        foreach (ProviderServiceMapping map in mappings)
        {
            map.IsDeleted = true;
            map.ModifiedAt = DateTime.UtcNow;
        }
        await _context.SaveChangesAsync();
    }

}
