using AppointmentBookingSystemCore.Helper;

namespace AppointmentBookingSystemCore.ViewModels;

public class ServiceResponse
{
    public List<ServiceDTO> Services { get; set; }
    public Pagination  Pagination { get; set; }
}
