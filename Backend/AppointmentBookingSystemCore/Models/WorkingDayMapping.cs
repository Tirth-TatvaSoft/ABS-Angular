using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppointmentBookingSystemCore.Models;

public class WorkingDayMapping
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int ProviderAvailabilityId { get; set; }

    [Required]
    public string WeekDay { get; set; }
    [Required]
    public bool IsDeleted { get; set; } = false;
    [Required]
    public DateTime CreatedAt { get; set; }
    [Required]
    public DateTime ModifiedAt { get; set; }

    [ForeignKey("ProviderAvailabilityId")]
    public virtual ProviderAvailability ProviderAvailability { get; set; }
}
