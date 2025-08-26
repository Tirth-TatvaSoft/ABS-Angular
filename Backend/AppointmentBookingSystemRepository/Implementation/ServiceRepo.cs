using AppointmentBookingSystemCore.Models;
using AppointmentBookingSystemRepository.Interface;
using Microsoft.EntityFrameworkCore;

namespace AppointmentBookingSystemRepository.Implementation;

public class ServiceRepo : IServiceRepo
{
    private readonly AppointmentBookingSystemDbContext _context;
    public ServiceRepo(AppointmentBookingSystemDbContext context)
    {
        _context = context;
    }
    public async Task<Service> GetServiceByName(string name)
    {
        return await _context.Services.FirstOrDefaultAsync(service => service.Name == name);
    }

    public async Task AddService(Service serviceDb)
    {


        await _context.Services.AddAsync(serviceDb);
        await _context.SaveChangesAsync();

    }

    public async Task EditService(Service service)
    {
        Service serviceDb = await _context.Services.FirstOrDefaultAsync(ser => ser.ServiceId == service.ServiceId);
        serviceDb.Name = service.Name;
        serviceDb.Duration = service.Duration;
        serviceDb.Description = service.Description;
        serviceDb.Price = service.Price;
        serviceDb.ModifiedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

    }
    public async Task DeleteService(int serviceId)
    {
        Service serviceDb = await _context.Services.FirstOrDefaultAsync(ser => ser.ServiceId == serviceId);
        serviceDb.IsDeleted = true;
        serviceDb.ModifiedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

    }

    public async Task<Service> GetServiceById(int serviceId)
    {
        Service service = await _context.Services.FirstOrDefaultAsync(ser => ser.ServiceId == serviceId);
        return service;
    }


    public async Task<(List<Service>, int)> GetServices(int pageNo, int pageSize, string search, string sortColumn, string currOrder)
    {
        int count = 0;
        search ??= "";
        List<Service> dbuser = await _context.Services.Include(spm => spm.ProviderServiceMappings).Where(m => !m.IsDeleted && (m.Name.ToLower().Contains(search.ToLower()) || m.Description.ToLower().Contains(search.ToLower()))).ToListAsync();

        if (dbuser != null)
        {
            // apply Sorting
            switch (sortColumn)
            {
                case "Duration":
                    dbuser = (currOrder == "desc") ? dbuser.OrderByDescending(a => a.Duration.TotalMinutes).ToList() : dbuser.OrderBy(a => a.Duration.TotalMinutes).ToList();
                    break;
                case "Price":
                    dbuser = (currOrder == "desc") ? dbuser.OrderByDescending(a => a.Price).ToList() : dbuser.OrderBy(a => a.Price).ToList();
                    break;
                case "Providers":
                    dbuser = (currOrder == "desc") ? dbuser.OrderByDescending(a => a.ProviderServiceMappings.Count).ToList() : dbuser.OrderBy(a => a.ProviderServiceMappings.Count).ToList();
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


    public async Task<(List<ProviderServiceMapping> servicesDb, int count)> GetServiceByProviderId(int providerId, int pageNo, int pageSize, string search, string sortColumn, string currOrder)
    {
        int count = 0;
        search ??= "";
        List<ProviderServiceMapping> dbuser = await _context.ProviderServiceMappings.Include(spm => spm.Services).Where(m => !m.IsDeleted && m.ProviderId == providerId && (m.Services.Name.ToLower().Contains(search.ToLower()) || m.Services.Description.ToLower().Contains(search.ToLower()))).ToListAsync();

        if (dbuser != null)
        {
            // apply Sorting
            switch (sortColumn)
            {
                case "Duration":
                    dbuser = (currOrder == "desc") ? dbuser.OrderByDescending(a => a.Services.Duration.TotalMinutes).ToList() : dbuser.OrderBy(a => a.Services.Duration.TotalMinutes).ToList();
                    break;
                case "Price":
                    dbuser = (currOrder == "desc") ? dbuser.OrderByDescending(a => a.Services.Price).ToList() : dbuser.OrderBy(a => a.Services.Price).ToList();
                    break;
                case "Providers":
                    dbuser = (currOrder == "desc") ? dbuser.OrderByDescending(a => a.Services.ProviderServiceMappings.Count).ToList() : dbuser.OrderBy(a => a.Services.ProviderServiceMappings.Count).ToList();
                    break;
                default:
                    dbuser = (currOrder == "desc") ? dbuser.OrderByDescending(a => a.Services.Name).ToList() : dbuser.OrderBy(a => a.Services.Name).ToList();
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

    public async Task<bool> IsPendingService(int serviceId)
    {
        List<Appointments> appointments = await _context.Appointments.Where(app => !app.IsDeleted && app.ServiceId == serviceId && app.Status == "Pending").ToListAsync();
        return appointments.Count != 0;
    }

}