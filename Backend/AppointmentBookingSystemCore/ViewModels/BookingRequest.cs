namespace AppointmentBookingSystemCore.ViewModels;

public class BookingRequest
{
    public int ProviderId { get; set; }
    public string Name { get; set; }
    public string Service { get; set; }
    public string Description { get; set; }
    public TimeSpan Duration { get; set; }
    public float Price { get; set; }
}
