using AppointmentBookingSystemCore.Helper;
using AppointmentBookingSystemCore.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AppointmentBookingSystemService.Interface;

public interface IProviderService
{
    public Task<bool> AssignService(int providerId, List<int> subscribeService);

    public Task<bool> DeleteProvider(int providerId);

    public Task<string> EditProvider(ProviderDTO provider);

    public Task<List<SelectListItem>> GetAllServices();
    public Task<List<ServiceDTO>> GetAllServicesId();

    public Task<ProviderDTO> GetProviderDetails(int providerId);

    public Task<(List<ProviderDTO>, int)> GetProviders(ProviderPagination providerPagination, int serviceId);
    public ProviderPagination UpdatePageDetails(ProviderPagination providerPagination);
}
