namespace AppointmentBookingSystemCore.Helper;

public class AuthResponse
{

    public int Id { get; set; }
    public string Email { get; set; } = null!;
    public string Name { get; set; } = null;
    public string Role { get; set; } = null!;
    public string Token { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
}
