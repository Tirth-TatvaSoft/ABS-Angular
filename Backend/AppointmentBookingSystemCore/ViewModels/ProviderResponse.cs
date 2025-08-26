using AppointmentBookingSystemCore.Helper;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AppointmentBookingSystemCore.ViewModels;

public class ProviderResponse
{
    public List<SelectListItem> Services { get; set; }
    public List<ProviderDTO> Providers { get; set; }
    public ProviderPagination Pagination { get; set; }
}
