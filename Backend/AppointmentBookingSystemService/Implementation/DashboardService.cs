using System.Globalization;
using AppointmentBookingSystemCore.Models;
using AppointmentBookingSystemCore.ViewModels;
using AppointmentBookingSystemRepository.Interface;
using AppointmentBookingSystemService.Interface;

namespace AppointmentBookingSystemService.Implementation;

public class DashboardService : IDashboardService
{
    private readonly IDashboardRepo _dashboardRepo;

    public DashboardService(IDashboardRepo dashboardRepo)
    {
        _dashboardRepo = dashboardRepo;
    }

    public async Task<ShowDashboard> GetDashboardData(string dateRange)
    {
        DateTime endDate = DateTime.Now;
        DateTime startDate = dateRange switch
        {
            "Today" => DateTime.Today,
            "Last7Days" => DateTime.Today.AddDays(-7),
            "ThisMonth" => new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1),
            _ => new DateTime(DateTime.Now.Year, 1, 1),
        };

        ShowDashboard dashboard = new();
        List<Appointments> appointments = await _dashboardRepo.GetAppointments(startDate, endDate);
        dashboard.TotalCustomers = await _dashboardRepo.GetTotalCustomers();
        dashboard.TotalProviders = await _dashboardRepo.GetTotalProviders();
        dashboard.ActiveProviders = await _dashboardRepo.GetActiveProviders();
        if (appointments.Count != 0)
        {

            dashboard.TotalAppointments = appointments.Count;
            dashboard.CompletedAppointments = GetCompletedAppointmentsCount(appointments);
            dashboard.PendingAppointments = GetPendingAppointmentsCount(appointments);
            dashboard.CancelledAppointments = GetCancelledAppointmentsCount(appointments);
            dashboard.Revenue = GetRevenue(appointments);

            List<(float, string)> revenueGraphData = GetRevenueGraph(appointments, startDate, dateRange);
            dashboard.RevenueGraphData = revenueGraphData.Select(x => x.Item1).ToList();
            dashboard.RevenueGraphDataLabel = revenueGraphData.Select(x => x.Item2).ToList();

            List<(float, string)> appointmentsGraphData = GetAppointmentDistributionGraph(appointments);
            dashboard.AppointmentsGraphData = appointmentsGraphData.Select(x => x.Item1).ToList();
            dashboard.AppointmentsGraphLabel = appointmentsGraphData.Select(x => x.Item2).ToList();

            List<(int, string)> prividersGraphData = GetProvidersGraph(appointments);
            dashboard.ProvidersGraphData = prividersGraphData.Select(x => x.Item1).ToList();
            dashboard.ProvidersGraphLabel = prividersGraphData.Select(x => x.Item2).ToList();
        }
        return dashboard;
    }

    #region  Graphs

    private List<(float, string)> GetRevenueGraph(List<Appointments> appointments, DateTime startDate, string dateRange)
    {
        List<(float Revenue, string label)> revenueData = [];
        // List<Appointments> filterAppointments = [];
        switch (dateRange)
        {
            case "Today":
                revenueData = appointments.Where(app => app.Status == "Completed")
                 .GroupBy(a => a.StartTime.Hour).OrderBy(a => a.Key)
                 .Select(g => ((float)g.Sum(b => b.Service.Price), DateTime.Today.AddHours(g.Key).ToString("hh:mm tt"))).ToList();
                break;
            case "Last7Days":
                revenueData = appointments
                     .Where(app => app.Status == "Completed")
                     .GroupBy(a => a.AppointmentDate.Date)
                     .OrderBy(g => g.Key)
                     .Select(g => ((float)g.Sum(b => b.Service.Price), g.Key.ToString("dddd", CultureInfo.InvariantCulture)))
                     .ToList();
                break;
            case "ThisMonth":
                revenueData = appointments
                     .Where(app => app.Status == "Completed" && app.AppointmentDate.Month == startDate.Month && app.AppointmentDate.Year == startDate.Year)
                     .GroupBy(a => a.AppointmentDate.Date).OrderBy(a => a.Key)
                     .Select(g => ((float)g.Sum(b => b.Service.Price), g.Key.Date.ToString("dd/MM/yy"))).ToList();
                break;
            default:
                revenueData = appointments
                     .Where(app => app.Status == "Completed" && app.AppointmentDate.Year == startDate.Year)
                     .GroupBy(a => a.AppointmentDate.Month)
                     .OrderBy(g => g.Key)
                     .Select(g => (
                         (float)g.Sum(b => b.Service.Price),
                         new DateTime(startDate.Year, g.Key, 1).ToString("MMM yyyy")
                    ))
                    .ToList();
                break;
        }
        return revenueData;
    }

    private List<(float, string)> GetAppointmentDistributionGraph(List<Appointments> appointments)
    {
        List<(float, string)> graphData = appointments
            .Where(app => app.Status == "Completed")
            .GroupBy(app => app.ServiceId)
            .Select(g => (
                (float)g.Count(),
                g.First().Service.Name
            ))
            .ToList();

        return graphData;
    }
    private List<(int, string)> GetProvidersGraph(List<Appointments> appointments)
    {
        List<(int, string)> graphData = appointments
            .Where(app => app.Status == "Completed")
            .GroupBy(app => app.ProviderId)
            .Select(g => (
                g.Count(),
                g.First().Provider.Name
            ))
            .ToList();

        return graphData;
    }

    #endregion

    #region Appointment Counts
    private float GetCancelledAppointmentsCount(List<Appointments> appointments)
    {
        int count = appointments.Where(app => app.Status == "Cancelled").Count();
        return (float)count / appointments.Count * 100;
    }

    private float GetPendingAppointmentsCount(List<Appointments> appointments)
    {
        int count = appointments.Where(app => app.Status == "Pending").Count();
        return (float)count / appointments.Count * 100;
    }

    private float GetCompletedAppointmentsCount(List<Appointments> appointments)
    {
        int count = appointments.Where(app => app.Status == "Completed").Count();
        return (float)count / appointments.Count * 100;
    }

    #endregion
   
    private float GetRevenue(List<Appointments> appointments)
    {
        float totalRevenue = 0;
        if (appointments != null)
        {
            foreach (Appointments app in appointments)
            {
                totalRevenue += app.Service.Price;
            }
        }
        return totalRevenue;
    }

}
