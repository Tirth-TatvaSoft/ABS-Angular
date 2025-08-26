namespace AppointmentBookingSystemCore.ViewModels;

public class ShowDashboard
{
    public int TotalAppointments { get; set; } = 0;
    public float CompletedAppointments { get; set; } = 0;
    public float CancelledAppointments { get; set; } = 0;
    public float PendingAppointments { get; set; } = 0;
    public int TotalCustomers { get; set; } = 0;
    public int TotalProviders { get; set; } = 0;
    public int ActiveProviders { get; set; } = 0;
    public float Revenue { get; set; } = 0;
    public List<float> RevenueGraphData { get; set; } = [];
    public List<string> RevenueGraphDataLabel { get; set; } = [];
    public List<float> AppointmentsGraphData { get; set; } = [];
    public List<string> AppointmentsGraphLabel { get; set; } = [];
    public List<int> ProvidersGraphData { get; set; } = [];
    public List<string> ProvidersGraphLabel { get; set; } = [];
}
