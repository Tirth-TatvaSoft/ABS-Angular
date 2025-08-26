using System.ComponentModel.DataAnnotations;

namespace AppointmentBookingSystemCore.Models;

public class Feedback
{
    [Key]
    public int FeedbackId { get; set; }
    [Required]
    [Range(1, 5)]
    public int Rating { get; set; }
    [StringLength(100)]
    public string Reviews { get; set; }
    [Required]
    public bool IsDeleted { get; set; }
    [Required]
    public DateTime CreatedAt { get; set; }
    [Required]
    public DateTime ModifiedAt { get; set; }

    public virtual ICollection<Appointments> Appointments { get; set; } = [];
}
