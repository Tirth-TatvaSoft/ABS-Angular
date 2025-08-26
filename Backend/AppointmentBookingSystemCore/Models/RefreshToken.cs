using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppointmentBookingSystemCore.Models;

public class RefreshToken
{
    [Key]
    public int Id { get; set; }
    [Required]
    public string Token { get; set; }
    [Required]
    public int UserId { get; set; }
    public DateTime CreatedDate { get; set; }
    [Required]
    public bool IsDeleted { get; set; }

    [ForeignKey("UserId")]
    public virtual Users User { get; set; }
}
