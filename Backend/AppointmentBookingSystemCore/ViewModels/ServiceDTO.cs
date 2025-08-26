using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentBookingSystemCore.ViewModels;

public class ServiceDTO
{
    public int ServiceId { get; set; }

    [Required(ErrorMessage = "Name Required")]
    [Remote("CheckExistingName", "Service", ErrorMessage = "This Service already exists")]
    [StringLength(25)]
    public string Name { get; set; }
    [StringLength(100)]
    public string Description { get; set; }

    [Required(ErrorMessage = "Duration Required")]
    public double Duration { get; set; }

    [Required(ErrorMessage = "Price Required")]
    [Range(1, 10000)]
    public float Price { get; set; }

    public int Providers { get; set; }
}
