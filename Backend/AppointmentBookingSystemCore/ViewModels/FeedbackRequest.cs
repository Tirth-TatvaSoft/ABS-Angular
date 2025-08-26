namespace AppointmentBookingSystemCore.ViewModels;

public class FeedbackRequest
{
    public int Rating { get; set; }
    public string Comment { get; set; }
    public int AppointmentId { get; set; }
}
