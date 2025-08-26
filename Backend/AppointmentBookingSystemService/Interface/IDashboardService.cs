using AppointmentBookingSystemCore.ViewModels;

namespace AppointmentBookingSystemService.Interface;

public interface IDashboardService
{
    public Task<ShowDashboard> GetDashboardData(string dateRange);

}
