using AppointmentBookingSystemCore.Models;
using AppointmentBookingSystemRepository.Interface;
using Microsoft.EntityFrameworkCore;

namespace AppointmentBookingSystemRepository.Implementation;

public class DashboardRepo : IDashboardRepo
{
    private readonly AppointmentBookingSystemDbContext _context;
    public DashboardRepo(AppointmentBookingSystemDbContext context)
    {
        _context = context;
    }

    public async Task<List<Appointments>> GetAppointments(DateTime startDate, DateTime endDate)
    {
        return await _context.Appointments.Include(a => a.Service).Include(a => a.Provider).Where(app => !app.IsDeleted &&
        app.AppointmentDate >= startDate &&
        app.AppointmentDate <= endDate
        ).ToListAsync();
    }

    public async Task<int> GetTotalAppointments(DateTime startDate, DateTime endDate)
    {
        return await _context.Appointments.Where(app => !app.IsDeleted &&
        app.AppointmentDate >= startDate &&
        app.AppointmentDate <= endDate
        && app.Status == "Completed").CountAsync();
    }

    public async Task<int> GetTotalCustomers()
    {
        return await _context.Users.Where(user => !user.IsDeleted &&
        user.Role == "Customer").CountAsync();
    }

    public async Task<int> GetTotalProviders()
    {
        return await _context.Users.Where(user => !user.IsDeleted &&
        user.Role == "Service Provider").CountAsync();
    }

    public async Task<int> GetActiveProviders()
    {
        return await _context.ProviderAvailabilities.Where(pa => !pa.IsDeleted &&
        pa.IsAvailable).CountAsync();
    }
}
