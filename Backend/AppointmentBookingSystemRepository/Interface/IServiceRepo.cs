
using AppointmentBookingSystemCore.Models;

namespace AppointmentBookingSystemRepository.Interface;

public interface IServiceRepo
{
    public Task AddService(Service serviceDb);
    public Task DeleteService(int serviceId);

    public Task EditService(Service serviceDb);
    public Task<Service> GetServiceById(int serviceId);
    public Task<Service> GetServiceByName(string name);
    public Task<(List<ProviderServiceMapping> servicesDb, int count)> GetServiceByProviderId(int providerId, int pageNo, int pageSize, string search, string sortColumn, string currOrder);

    public Task<(List<Service>,int)> GetServices(int pageNo, int pageSize, string search, string sortColumn, string currOrder);
    public Task<bool> IsPendingService(int serviceId);
}
