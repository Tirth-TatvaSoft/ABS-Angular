
using AppointmentBookingSystemCore.Models;

namespace AppointmentBookingSystemRepository.Interface;

public interface IDashboardRepo
{
    public Task<List<Appointments>> GetAppointments(DateTime startDate, DateTime endDate);

    public Task<int> GetTotalAppointments(DateTime startDate, DateTime endDate);
    public Task<int> GetTotalCustomers();
    public Task<int> GetTotalProviders();
    public Task<int> GetActiveProviders();

}
