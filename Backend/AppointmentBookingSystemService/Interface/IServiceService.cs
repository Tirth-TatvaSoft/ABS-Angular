using AppointmentBookingSystemCore.Helper;
using AppointmentBookingSystemCore.ViewModels;

namespace AppointmentBookingSystemService.Interface;

public interface IServiceService
{
    public Task<string> AddEditService(ServiceDTO service);
    public Task<bool> CheckExistingService(string name);

    public Task<bool> DeleteService(int serviceId);
    public Task<(List<ServiceDTO>,int)> GetServices(Pagination page);
    public Task<(List<ServiceDTO>, int)> GetServicesByProvider(int userId, Pagination pagination);

    public Task<ServiceDTO> GetServicesDetails(int serviceId);

    public Pagination UpdatePageDetails(Pagination pagination);

}
