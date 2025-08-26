using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppointmentBookingSystemCore.Models;

public class ProviderServiceMapping
{
    [Key]
    public int Id { get; set; }
    [Required]
    public int ProviderId { get; set; }
    [Required]
    public int ServiceId { get; set; }
    [Required]
    public bool  IsDeleted { get; set; }
    [Required]
    public DateTime CreatedAt { get; set; }
    [Required]
    public DateTime ModifiedAt { get; set; }
    
    [ForeignKey("ProviderId")]
    public virtual Users Providers { get; set; }
    [ForeignKey("ServiceId")]
    public virtual Service Services { get; set; }
    
}
