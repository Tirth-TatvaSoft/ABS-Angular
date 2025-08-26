using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppointmentBookingSystemCore.Models;

public class ProviderBreak
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int ProviderId { get; set; }

    [Required]
    public DateOnly Date { get; set; }

    [Required]
    public TimeOnly StartTime { get; set; }

    [Required]
    public TimeOnly EndTime { get; set; }

    [ForeignKey("ProviderId")]
    public virtual Users Provider { get; set; }
}
