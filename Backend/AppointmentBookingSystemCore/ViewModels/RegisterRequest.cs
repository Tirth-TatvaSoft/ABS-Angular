using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
namespace AppointmentBookingSystemCore.ViewModels;

public class RegisterRequest
{
    [Required(ErrorMessage = "Email Required")]
    [Remote("CheckExistingEmail", "Login", ErrorMessage = "Email already exists")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Full Name Required")]
    public string FullName { get; set; }

    [Required(ErrorMessage = "Phone No. Required")]
    [RegularExpression(@"^\(?([1-9]{1})\)?([0-9]{9})$",
                   ErrorMessage = "Please enter valid Phone No.")]
    public string PhoneNo { get; set; }

    [Required(ErrorMessage = "Role Required")]
    public string Role { get; set; }
}
