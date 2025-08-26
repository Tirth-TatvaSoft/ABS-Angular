namespace AppointmentBookingSystemCore.ViewModels;

public class TodaysScheduleViewModel
{
    public List<ShowMyBooking> Appointments { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public List<BreakViewModel> Breaks { get; set; }
}

public class BreakViewModel
{

    public int BreakId { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public DateOnly Date { get; set; }
    public int ProviderId { get; set; }
}
