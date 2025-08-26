
using AppointmentBookingSystemCore.Models;
namespace AppointmentBookingSystemRepository.Interface;

public interface IProviderRepo
{
    public  Task<int> AddProviderAvailibility(ProviderAvailability providerAvailability);
    public Task AddRecurringDaysMapping(List<WorkingDayMapping> workingDayMappingDb);
    public Task DeleteProvider(int providerId);
    public Task DeleteProviderRecurringMapping(int availabilityId);

    public Task DeleteProviderServiceMapping(int providerId);
    public Task EditProvider(Users providerDb);
    public Task<List<Appointments>> GetPendingAppointments(int providerId);
    public Task<ProviderAvailability> GetProviderAvaibility(int providerId);

    public Task<Users> GetProviderById(int providerId);

    public Task<(List<Users>,int)> GetProviders(int pageNo, int pageSize, string search, string sortColumn, string currOrder, int serviceId);
    public Task<bool> IsBookedForService(int serviceId);
    public Task<bool> IsDeletable(int providerId);
    public  Task UpdateProviderAvaibility(ProviderAvailability providerAvailabilityDb);

    public Task UpdateProviderSubscribe(List<ProviderServiceMapping> mappings, int providerId);
}
