using System.ComponentModel.DataAnnotations;

namespace AppointmentBookingSystemCore.ViewModels;

public class ChangePasswordRequest
{
    [Required(ErrorMessage ="Current Password Required")]
    public string CurrentPassword { get; set; }
    [MaxLength(20)]
    [Required(ErrorMessage = "New Password Required")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?^.#&])[A-Za-z\d@$!%*?^.#&]{8,15}$",
       ErrorMessage = "Password must be of 8-15 characters,\n including 1 uppercase, 1 lowercase, 1 number, and 1 among @$!%*?^.#&")]
    public string NewPassword { get; set; }

    [MaxLength(20)]
    [Required(ErrorMessage = "Confirm Password Required")]
    [Compare("NewPassword", ErrorMessage = "Password does not match.")]
    public string ConfirmPassword { get; set; }
}
