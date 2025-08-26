namespace AppointmentBookingSystemCore.ViewModels;

public class    ShowMyBooking
{
    public int AppointmentId { get; set; }
    public int ServiceId { get; set; }
    public string ServiceName { get; set; }
    public TimeSpan Duration { get; set; }
    public float Price { get; set; }
    public int ProviderId { get; set; }
    public string ProviderName { get; set; }
    public string ProviderPhoneNo { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; }
    public string CustomerPhoneNo { get; set; }
    public DateTime? Date { get; set; }
    public TimeOnly? StartTime { get; set; }
    public TimeOnly? EndTime { get; set; }
    public string Status { get; set; }
}
