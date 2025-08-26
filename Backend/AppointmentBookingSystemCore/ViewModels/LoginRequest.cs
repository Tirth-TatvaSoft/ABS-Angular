using System.ComponentModel.DataAnnotations;
namespace AppointmentBookingSystemCore.ViewModels;

public class LoginRequest
{
    [Required(ErrorMessage = "Email Required")]
    [MaxLength(50)]
    public string Email { get; set; }

    [MaxLength(20)]
    [Required(ErrorMessage = "Password Required")]
    public string Password { get; set; }

    public bool RememberMe { get; set; }
}
