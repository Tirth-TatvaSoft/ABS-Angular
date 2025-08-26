namespace AppointmentBookingSystemCore.ViewModels;

public class BookingRequestPayload
{
    public TimeOnly AppointmentTime { get; set; }
    public int AppointmentService { get; set; }
    public DateTime AppointmentDate { get; set; }
    public int AppointmentProvider { get; set; }
    public int CustomerId { get; set; }
}
