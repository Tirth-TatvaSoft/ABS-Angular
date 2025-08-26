namespace AppointmentBookingSystemCore.ViewModels;

public class TodaysScheduleRequest
{
    public DateOnly Date { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public int ProviderId { get; set; }
    public bool EnableTimeEdit { get; set; }
}
