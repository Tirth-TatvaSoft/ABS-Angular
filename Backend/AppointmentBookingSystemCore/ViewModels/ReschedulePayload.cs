namespace AppointmentBookingSystemCore.ViewModels;

public class ReschedulePayload
{
    public BookingParameter BookingParameter { get; set; }
    public int AppointmentProvider { get; set; }
    public int CustomerId { get; set; }
}
