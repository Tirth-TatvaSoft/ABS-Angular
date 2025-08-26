using AppointmentBookingSystemCore.Models;
using AppointmentBookingSystemRepository.Interface;
using Microsoft.EntityFrameworkCore;

namespace AppointmentBookingSystemRepository.Implementation;

public class CustomerRepo(AppointmentBookingSystemDbContext context) : ICustomerRepo
{
    private readonly AppointmentBookingSystemDbContext _context = context;

    public async Task<(List<Appointments> appointments, int count)> GetAppointmentsByCustomerId(int pageNo, int pageSize, string search, string sortColumn, string currOrder, int customerId)
    {
        int count = 0;
        search ??= "";
        List<Appointments> appointments = await _context.Appointments
        .Include(a => a.Provider)
        .Include(b => b.Service)
        .Where(app => !app.IsDeleted &&
        app.CustomerId == customerId &&
        (
            app.Provider.Name.ToLower().Contains(search.ToLower()) ||
            app.Provider.PhoneNo.ToLower().Contains(search.ToLower()) ||
            app.Service.Name.ToLower().Contains(search.ToLower()) ||
            app.AppointmentDate.ToString().Contains(search.ToLower()))
        ).ToListAsync();
        if (appointments != null)
        {
            // apply Sorting
            switch (sortColumn)
            {
                case "ServiceName":
                    appointments = (currOrder == "desc") ? appointments.OrderByDescending(a => a.Service.Name).ToList() : appointments.OrderBy(a => a.Service.Name).ToList();
                    break;
                case "ProviderName":
                    appointments = (currOrder == "desc") ? appointments.OrderByDescending(a => a.Provider.Name).ToList() : appointments.OrderBy(a => a.Provider.Name).ToList();
                    break;
                case "Price":
                    appointments = (currOrder == "desc") ? appointments.OrderByDescending(a => a.Service.Price).ToList() : appointments.OrderBy(a => a.Service.Price).ToList();
                    break;
                case "Date":
                    appointments = (currOrder == "desc") ? appointments.OrderByDescending(a => a.AppointmentDate).ToList() : appointments.OrderBy(a => a.AppointmentDate).ToList();
                    break;
                case "StartTime":
                    appointments = (currOrder == "desc") ? appointments.OrderByDescending(a => a.StartTime).ToList() : appointments.OrderBy(a => a.StartTime).ToList();
                    break;
                case "Status":
                    appointments = (currOrder == "desc") ? appointments.OrderByDescending(a => a.Status).ToList() : appointments.OrderBy(a => a.Status).ToList();
                    break;
                default:
                    appointments = (currOrder == "desc") ? appointments.OrderByDescending(a => a.AppointmentDate).ToList() : appointments.OrderBy(a => a.AppointmentDate).ToList();
                    break;
            }
            count = appointments.Count;
            if (pageSize != 0)
            {
                appointments = appointments.Skip(pageNo * pageSize).Take(pageSize).ToList();
            }
        }
        return (appointments, count);
    }

    public async Task<(List<Appointments> appointments, int count)> GetAppointmentsByProviderId(int pageNo, int pageSize, string search, string sortColumn, string currOrder, int providerId, string dateFilter)
    {
        int count = 0;
        search ??= "";
        List<Appointments> appointments = await _context.Appointments
        .Include(a => a.Customer)
        .Include(b => b.Service)
        .Where(app => !app.IsDeleted &&
        app.ProviderId == providerId &&
        app.Status != "Cancelled" &&
        (
            app.Customer.Name.ToLower().Contains(search.ToLower()) ||
            app.Customer.PhoneNo.ToLower().Contains(search.ToLower()) ||
            app.Service.Name.ToLower().Contains(search.ToLower()) ||
            app.AppointmentDate.ToString().Contains(search.ToLower()))
        ).ToListAsync();
        if (appointments != null)
        {
            appointments = dateFilter switch
            {
                "Today" => [.. appointments.Where(app => app.AppointmentDate == DateTime.Now.Date)],
                "Pending" => [.. appointments.Where(app => app.Status == "Pending")],
                _ => [.. appointments.Where(app => app.Status == "Pending")],
            };

            // apply Sorting

            switch (sortColumn)
            {
                case "ServiceName":
                    appointments = (currOrder == "desc") ? appointments.OrderByDescending(a => a.Service.Name).ToList() : appointments.OrderBy(a => a.Service.Name).ToList();
                    break;
                case "CustomerName":
                    appointments = (currOrder == "desc") ? appointments.OrderByDescending(a => a.Customer.Name).ToList() : appointments.OrderBy(a => a.Customer.Name).ToList();
                    break;
                case "Price":
                    appointments = (currOrder == "desc") ? appointments.OrderByDescending(a => a.Service.Price).ToList() : appointments.OrderBy(a => a.Service.Price).ToList();
                    break;
                case "Date":
                    appointments = (currOrder == "desc") ? appointments.OrderByDescending(a => a.AppointmentDate).ToList() : appointments.OrderBy(a => a.AppointmentDate).ToList();
                    break;
                case "StartTime":
                    appointments = (currOrder == "desc") ? appointments.OrderByDescending(a => a.StartTime).ToList() : appointments.OrderBy(a => a.StartTime).ToList();
                    break;
                case "Status":
                    appointments = (currOrder == "desc") ? appointments.OrderByDescending(a => a.Status).ToList() : appointments.OrderBy(a => a.Status).ToList();
                    break;
                default:
                    appointments = (currOrder == "desc") ? appointments.OrderByDescending(a => a.AppointmentDate).ToList() : appointments.OrderBy(a => a.AppointmentDate).ToList();
                    break;
            }
            count = appointments.Count;
            if (pageSize != 0)
            {
                appointments = appointments.Skip(pageNo * pageSize).Take(pageSize).ToList();
            }
        }
        return (appointments, count);
    }

    public async Task<List<ProviderBreak>> GetBreaksByProviderId(int providerId)
    {
        return await _context.ProviderBreaks.Where(provider => provider.ProviderId == providerId).ToListAsync();
    }

}
