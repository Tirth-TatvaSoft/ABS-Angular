using AppointmentBookingSystemCore.Helper;
using AppointmentBookingSystemCore.ViewModels;

namespace AppointmentBookingSystemService.Interface;

public interface ILoginService
{
    public Task<bool> ChangePassword(ChangePasswordRequest credentials, int id);

    public Task<bool> CheckExistingEmail(string email);
    public Task<ProfileDTO> GetUserDetails(int userId);
    public Task<UserSession> GetUserSession(string email);

    public Task<bool> Register(RegisterRequest register);
    public Task<bool> ResetPassword(ResetRequest user);
    public Task<bool> SendLink(string forgotPasswordEmail);

    public Task SetRefeshToken(string jwtRefreshToken, int userId);

    public Task<bool> SignIn(LoginRequest login);
    public Task<bool> UpdateProfile(ProfileDTO profile);

    public Task<ResetRequest> ValidateLink(string email, string token);

    public Task<bool> ValidateRefreshToken(string token);
}
