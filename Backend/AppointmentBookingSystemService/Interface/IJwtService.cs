
namespace AppointmentBookingSystemService.Interface;

public interface IJwtService
{
    public string GenerateJwtToken( string role,string email);
    public string GenereateRefreshToken(Guid tokenString);

}
