using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppointmentBookingSystemCore.Models;

public class Appointments
{
    [Key]
    public int AppointmentId { get; set; }
    [Required]
    public int ProviderId { get; set; }
    [Required]
    public int CustomerId { get; set; }
    [Required]
    public int ServiceId { get; set; }
    [Required]
    [Column(TypeName = "timestamp without time zone")]
    public DateTime AppointmentDate { get; set; }
    [Required]
    public TimeOnly StartTime { get; set; }
    [Required]
    public TimeOnly EndTime { get; set; }
    [Required]
    public string Status { get; set; }
    [Required]
    public DateTime CreatedAt { get; set; }
    [Required]
    public DateTime ModifiedAt { get; set; }
    [Required]
    public bool IsDeleted { get; set; }
    public int? FeedbackId { get; set; }

    [ForeignKey("ProviderId")]
    public virtual Users Provider { get; set; }
    [ForeignKey("CustomerId")]
    public virtual Users Customer { get; set; }
    [ForeignKey("ServiceId")]
    public virtual Service Service { get; set; }
    [ForeignKey("FeedbackId")]
    public virtual Feedback Feedback { get; set; }

}

