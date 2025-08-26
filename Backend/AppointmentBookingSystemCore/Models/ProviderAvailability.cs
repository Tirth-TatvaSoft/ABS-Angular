using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppointmentBookingSystemCore.Models;

public class ProviderAvailability
{
    [Key]
    public int AvailabilityId { get; set; }
    [Required]
    public int ProviderId { get; set; }
    [Required]
    public TimeOnly StartTime { get; set; }
    [Required]
    public TimeOnly EndTime { get; set; }
    public TimeOnly? TodaysStartTime { get; set; }
    public TimeOnly? TodaysEndTime { get; set; }
    [Required]
    public bool IsRecurring { get; set; }
    [Required]
    public bool IsAvailable { get; set; }
    [Required]
    public bool IsDeleted { get; set; }
    [Required]
    public DateTime CreatedAt { get; set; }
    [Required]
    public DateTime ModifiedAt { get; set; }

    [ForeignKey("ProviderId")]
    public virtual Users User { get; set; }

    public virtual ICollection<WorkingDayMapping> WorkingDayMappings { get; set; } = [];
}
