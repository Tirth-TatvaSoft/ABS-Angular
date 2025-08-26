using System.ComponentModel.DataAnnotations;

namespace AppointmentBookingSystemCore.ViewModels;

public class ResetRequest
{
    [MaxLength(20)]
    [Required(ErrorMessage = "Password Required")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?^.#&])[A-Za-z\d@$!%*?^.#&]{8,15}$",
        ErrorMessage = "Password must be of 8-15 characters,\n including 1 uppercase, 1 lowercase, 1 number, and 1 special character.")]
    public string Password { get; set; }

    [MaxLength(20)]
    [Required(ErrorMessage = "Confirm Password Required")]
    [Compare("Password", ErrorMessage = "Password does not match.")]
    public string ConfirmPassword { get; set; }

    public string Email { get; set; }

    [Required(ErrorMessage = "Link Expired")]
    public string Token { get; set; }
}
