using System.ComponentModel.DataAnnotations;
using AppointmentBookingSystemCore.Helper;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentBookingSystemCore.ViewModels;

public class ProviderDTO
{
    public int ProviderId { get; set; }

    [Required(ErrorMessage = "Name Required")]
    [Remote("CheckExistingName", "Provider", ErrorMessage = "This Name already exists")]
    [StringLength(25)]
    public string Name { get; set; }

    [Required]
    public string Email { get; set; }

    [Required(ErrorMessage = "PhoneNo Required")]
    [StringLength(10)]
    public string PhoneNo { get; set; }
    public string? ProfileImage { get; set; }
    public bool IsAvailable { get; set; }
    public bool IsRecurring { get; set; }

    [Required(ErrorMessage = "Start Time Required")]
    public TimeOnly? StartTime { get; set; }

    [Required(ErrorMessage = "End Time Required")]
    public TimeOnly? EndTime { get; set; }
    public List<int> Services { get; set; }
    public List<string> DaysOfWeek { get; set; }
    public int ProviderAvailabilityId { get; set; }
}
