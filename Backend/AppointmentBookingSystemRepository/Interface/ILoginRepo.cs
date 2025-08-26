using AppointmentBookingSystemCore.Models;
using AppointmentBookingSystemCore.ViewModels;

namespace AppointmentBookingSystemRepository.Interface;

public interface ILoginRepo
{
    public Task<bool> Authenticate(string email, string password);
    public Task<RefreshToken> GetRefreshToken(string token);

    public Task<Users> GetUserByEmail(string email);
    public Task<Users> GetUserById(int id);

    public Task<Users> GetUserDetails(int userId);

    public Task Register(Users user);
    public Task<bool> ResetPassword(ResetRequest user);
    public Task SetJwtRefreshToken(string jwtRefreshToken, int userId);
    public Task SetToken(string forgotPasswordEmail, string guid);
    public Task UpdateUser(Users user);
    public Task<bool> ValidateToken(string email, string token);
    public bool ValidateUser(string forgotPasswordEmail);
}
