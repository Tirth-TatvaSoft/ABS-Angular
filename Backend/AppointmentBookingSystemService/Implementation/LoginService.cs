using AppointmentBookingSystemCore.Helper;
using AppointmentBookingSystemCore.Models;
using AppointmentBookingSystemCore.ViewModels;
using AppointmentBookingSystemRepository.Interface;
using AppointmentBookingSystemService.Interface;
using AppointmentBookingSystemService.Mappers;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace AppointmentBookingSystemService.Implementation;

public class LoginService : ILoginService
{
    private readonly ILoginRepo _loginRepo;
    private readonly IBookingRepo _bookingRepo;
    private readonly LoginMapper _loginMapper;
    private readonly IJwtService _jwtService;
    private readonly IConfiguration _config;
    private readonly IMailService _mailService;
    private readonly IProviderAvailabilityRepo _providerAvailabilityRepo;
    public LoginService(IBookingRepo bookingRepo, IProviderAvailabilityRepo providerAvailabilityRepo, ILoginRepo loginRepo, LoginMapper loginMapper, IMailService mailService, IJwtService jwtService, IConfiguration config)
    {
        _providerAvailabilityRepo = providerAvailabilityRepo;
        _bookingRepo = bookingRepo;
        _config = config;
        _jwtService = jwtService;
        _mailService = mailService;
        _loginMapper = loginMapper;
        _loginRepo = loginRepo;
    }

    #region  Session and Token
    public async Task<UserSession> GetUserSession(string email)
    {
        Users user = await _loginRepo.GetUserByEmail(email);
        if (user != null)
        {
            UserSession session = _loginMapper.MapUsersToUSerSession(user);
            return session;
        }
        else
        {
            return null;
        }
    }

    public async Task SetRefeshToken(string jwtRefreshToken, int userId)
    {
        await _loginRepo.SetJwtRefreshToken(jwtRefreshToken, userId);
    }

    public async Task<bool> ValidateRefreshToken(string token)
    {
        RefreshToken refreshToken = await _loginRepo.GetRefreshToken(token);
        if (refreshToken != null)
        {
            if (refreshToken.CreatedDate.AddDays(30) < DateTime.Now)
            {
                return false;
            }
            await _loginRepo.SetJwtRefreshToken(refreshToken.Token, refreshToken.UserId);
            UserSession session = await GetUserSession(refreshToken.User.Email);
            CookieOptions cookie = new()
            {
                HttpOnly = true,
                Secure = true,
                Expires = DateTime.UtcNow.AddDays(7)
            };
            string jwtToken = _jwtService.GenerateJwtToken(session.Role, session.Email);
            return true;
        }
        return false;
    }

    #endregion

    #region SignIn/Register 

    public async Task<bool> SignIn(LoginRequest login)
    {
        bool isAuthenticated = await _loginRepo.Authenticate(login.Email, login.Password);
        return isAuthenticated;
    }
    public async Task<bool> Register(RegisterRequest register)
    {
        Users user = _loginMapper.MapRegisterToUsers(register);
        string tempPassword = GenerateTemporaryPassword(9);
        user.HashPassword = BCrypt.Net.BCrypt.HashPassword(tempPassword);
        user.Email = user.Email.ToLower();
        user.CreatedAt = DateTime.UtcNow;
        user.ModifiedAt = DateTime.UtcNow;
        string emailBody = await GetMailBody(register.Email, tempPassword);
        bool isMailSent = await _mailService.SendEmail(user.Email, emailBody);
        await _loginRepo.Register(user);
        return isMailSent;
    }

    private string GenerateTemporaryPassword(int length)
    {
        const string upperCase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        const string lowerCase = "abcdefghijklmnopqrstuvwxyz";
        const string digits = "0123456789";
        const string specialChars = "!@#$%^&*.";
        const string allChars = upperCase + lowerCase + digits + specialChars;

        Random random = new();
        char[] password = new char[length];
        password[0] = upperCase[random.Next(upperCase.Length)];
        password[1] = lowerCase[random.Next(lowerCase.Length)];
        password[2] = digits[random.Next(digits.Length)];
        password[3] = specialChars[random.Next(specialChars.Length)];
        for (int i = 4; i < length; i++)
        {
            password[i] = allChars[random.Next(allChars.Length)];
        }
        return new string(password.OrderBy(x => random.Next()).ToArray());
    }

    #endregion

    public async Task<string> GetMailBody(string Username, string Password)
    {
        string emailBody = await _mailService.GetEmailBodyAsync("RegisterUser.html");
        emailBody = emailBody.Replace("{{Username}}", Username);
        emailBody = emailBody.Replace("{{Password}}", Password);
        return emailBody;
    }

    #region Reset Password
    public async Task<ResetRequest> ValidateLink(string email, string token)
    {
        bool isvalid = await _loginRepo.ValidateToken(email, token);
        if (isvalid)
        {
            return new ResetRequest { Email = email, Token = token };
        }
        else
        {
            return new ResetRequest { Email = string.Empty, Token = string.Empty };
        }
    }

    public async Task<bool> ResetPassword(ResetRequest user)
    {
        bool isvalid = await _loginRepo.ValidateToken(user.Email, user.Token);
        if (isvalid) return await _loginRepo.ResetPassword(user);
        else return false;
    }

    public async Task<bool> SendLink(string forgotPasswordEmail)
    {
        bool isvalid = _loginRepo.ValidateUser(forgotPasswordEmail);
        if (isvalid)
        {
            string emailBody = await _mailService.GetEmailBodyAsync("ResetLink.html");
            string guid = Guid.NewGuid().ToString();
            await _loginRepo.SetToken(forgotPasswordEmail, guid);
            string url = _config.GetValue<string>("RequestURL:Angular")!;
            string resetPasswordLink = url + $"/reset-password?email={forgotPasswordEmail}&token={guid}";
            emailBody = emailBody.Replace("{{reset_link}}", resetPasswordLink);
            bool isMailSent = await _mailService.SendEmail(forgotPasswordEmail, emailBody);
        }
        return isvalid;
    }

    #endregion
    public async Task<bool> CheckExistingEmail(string email)
    {
        Users user = await _loginRepo.GetUserByEmail(email);
        return user != null;
    }

    #region profile update
    public async Task<ProfileDTO> GetUserDetails(int userId)
    {
        Users user = await _loginRepo.GetUserDetails(userId);
        ProfileDTO profile = _loginMapper.MapUsersToProfile(user);

        if (user != null)
        {
            if (user.Role == "Service Provider")
            {
                profile.IsAvailable = user.ProviderAvailabilities.FirstOrDefault()?.IsAvailable ?? false;
            }
        }

        return profile;
    }

    public async Task<bool> UpdateProfile(ProfileDTO profile)
    {
        Users user = await _loginRepo.GetUserByEmail(profile.Email);
        user.Name = profile.Name;
        user.PhoneNo = profile.PhoneNo;
        user.ModifiedAt = DateTime.UtcNow;

        // Handle image upload
        if (profile.ProfileImageFile != null && profile.ProfileImageFile.Length > 0)
        {
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "ProfileImages");
            Directory.CreateDirectory(uploadsFolder);

            // Delete old image if exists
            if (!string.IsNullOrEmpty(user.ProfileImage))
            {
                var oldPath = Path.Combine(uploadsFolder, user.ProfileImage);
                if (System.IO.File.Exists(oldPath))
                    System.IO.File.Delete(oldPath);
            }

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(profile.ProfileImageFile.FileName)}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await profile.ProfileImageFile.CopyToAsync(stream);

            user.ProfileImage = fileName; // 👈 Save file name in DB
        }

        await _loginRepo.UpdateUser(user);

        if (user.Role == "Service Provider")
        {
            bool isFree = await _bookingRepo.TodaysAppointments(profile.UserId);
            if (isFree || profile.IsAvailable)
            {
                ProviderAvailability availability = await _providerAvailabilityRepo.GetAvaibility(profile.UserId);
                availability.IsAvailable = profile.IsAvailable;
                await _providerAvailabilityRepo.UpdateProviderAvaibility(availability);
                return true;
            }
            return false;
        }

        return true;
    }

    #endregion

    #region Change Password 
    public async Task<bool> ChangePassword(ChangePasswordRequest credentials, int id)
    {
        Users user = await _loginRepo.GetUserById(id);
        if (user == null)
        {
            return false;
        }
        user.HashPassword = BCrypt.Net.BCrypt.HashPassword(credentials.NewPassword);
        user.ModifiedAt = DateTime.UtcNow;
        await _loginRepo.UpdateUser(user);
        return true;
    }

    #endregion

}
