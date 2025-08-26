using AppointmentBookingSystemCore.Models;

namespace AppointmentBookingSystemRepository.Interface;

public interface ICustomerRepo
{
    public Task<(List<Appointments> appointments, int count)> GetAppointmentsByCustomerId(int pageNo, int pageSize, string search, string sortColumn, string currOrder, int customerId);
    public Task<(List<Appointments> appointments, int count)> GetAppointmentsByProviderId(int pageNo, int pageSize, string search, string sortColumn, string currOrder, int userId, string dateFilter);
    public Task<List<ProviderBreak>> GetBreaksByProviderId(int providerId);

}
