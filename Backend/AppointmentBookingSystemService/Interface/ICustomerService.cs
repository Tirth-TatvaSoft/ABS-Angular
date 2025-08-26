using AppointmentBookingSystemCore.Helper;
using AppointmentBookingSystemCore.ViewModels;

namespace AppointmentBookingSystemService.Interface;

public interface ICustomerService
{
    public Task<(List<ShowMyBooking>, int)> GetBookingsByCustomerId(Pagination pagination, int userId);
    public Task<(List<ShowMyBooking>, int)> GetBookingsByProviderId(Pagination pagination, int userId, string dateFilter);
    public Pagination UpdatePageDetails(Pagination pagination);
}
