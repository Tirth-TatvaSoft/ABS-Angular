using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppointmentBookingSystemCore.Models;

public class Users
{
    [Key]
    public int UserId { get; set; }
    [Required]
    [StringLength(25)]
    public string Name { get; set; }
    [Required]
    [StringLength(50)]
    public string Email { get; set; }
    [Required]
    [StringLength(10)]
    public string PhoneNo { get; set; }
    [Required]
    public string HashPassword { get; set; }
    public string ResetToken { get; set; }
    [Required]
    public string Role { get; set; }
    public string ProfileImage { get; set; }
    [Required]
    public bool IsDeleted { get; set; } = false;
    [Required]
    public DateTime CreatedAt { get; set; }
    [Required]
    public DateTime ModifiedAt { get; set; }

    public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = [];
    public virtual ICollection<ProviderAvailability> ProviderAvailabilities { get; set; } = [];
    public virtual ICollection<ProviderServiceMapping> ProviderServiceMappings { get; set; } = [];
    public virtual ICollection<ProviderBreak> ProviderBreaks { get; set; } = [];
    [InverseProperty("Provider")]
    public virtual ICollection<Appointments> AppointmentProviders { get; set; } = [];
    [InverseProperty("Customer")]
    public virtual ICollection<Appointments> AppointmentCustomers { get; set; } = [];

}
