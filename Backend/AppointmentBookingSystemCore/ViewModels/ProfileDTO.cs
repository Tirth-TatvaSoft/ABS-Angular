using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace AppointmentBookingSystemCore.ViewModels;

public class ProfileDTO
{
    public int UserId { get; set; }

    [Required(ErrorMessage = "Name Required")]
    [StringLength(25)]
    public string Name { get; set; }

    [Required]
    public string Email { get; set; }

    [Required(ErrorMessage = "PhoneNo Required")]
    [StringLength(10)]
    public string PhoneNo { get; set; }

    public bool IsAvailable { get; set; }
    public IFormFile ProfileImageFile { get; set; }
    public string ProfileImage { get; set; }
}
