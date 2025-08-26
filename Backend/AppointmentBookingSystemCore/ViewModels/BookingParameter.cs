using System.ComponentModel.DataAnnotations;

namespace AppointmentBookingSystemCore.ViewModels;

public class BookingParameter
{
    [Required(ErrorMessage = "Start Time Required")]
    public DateTime? Date { get; set; }
    [Required(ErrorMessage = "Start Time Required")]
    public TimeOnly? StartTime { get; set; }

    [Required(ErrorMessage = "End Time Required")]
    public TimeOnly? EndTime { get; set; }

    [Required(ErrorMessage = "Service Required")]
    public int Service { get; set; }
    public int AppointmentId { get; set; }
}
