using System.ComponentModel.DataAnnotations;

namespace AppointmentBookingSystemCore.Interface;

public interface IBase
{
    [Required]
    public bool IsDeleted { get; set; }
}
 