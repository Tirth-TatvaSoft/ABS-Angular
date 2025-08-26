using System.ComponentModel.DataAnnotations;
using AppointmentBookingSystemCore.Interface;
namespace AppointmentBookingSystemCore.Models;

public class Service : IBase
{
    [Key]
    public int ServiceId { get; set; }
    [Required]
    [StringLength(25)]
    public string Name { get; set; }
    [StringLength(100)]
    public string Description { get; set; }
    public TimeSpan Duration { get; set; }
    [Required]
    [MinLength(1)]
    public float Price { get; set; }
    [Required]
    public bool IsDeleted { get; set; }
    [Required]
    public DateTime CreatedAt { get; set; }
    [Required]
    public DateTime ModifiedAt { get; set; }

    public virtual ICollection<ProviderServiceMapping> ProviderServiceMappings { get; set; } = [];
     public virtual ICollection<Appointments> Serivces { get; set; } = [];

}
