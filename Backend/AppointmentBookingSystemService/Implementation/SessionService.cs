using System.Text.Json;
using AppointmentBookingSystemCore.Helper;
using AppointmentBookingSystemService.Interface;
using Microsoft.AspNetCore.Http;

namespace AppointmentBookingSystemService.Implementation;

public class SessionService : ISessionService
{
    private readonly ILoginService _loginService;
    private readonly IJwtService _jwtService;
    public SessionService(ILoginService loginService, IJwtService jwtService)
    {
        _jwtService = jwtService;
        _loginService = loginService;
    }
    public async Task SetSessionCookie(HttpContext context, string email, bool rememberMe)
    {
        UserSession session = await _loginService.GetUserSession(email);
        context.Session.SetString("UserSession", JsonSerializer.Serialize(session));
        CookieOptions cookie = new()
        {
            HttpOnly = true,
            Secure = true,
            Expires = rememberMe ? DateTime.UtcNow.AddDays(7) : DateTime.UtcNow.AddDays(1)
        };
        string jwtToken = _jwtService.GenerateJwtToken(session.Role, session.Email);
        context.Response.Cookies.Append("JwtToken", jwtToken, cookie);
        // context.Session.SetString("JwtToken", jwtToken);
        if (rememberMe)
        {
            Guid tokenString = Guid.NewGuid();
            string jwtRefreshToken = _jwtService.GenereateRefreshToken(tokenString);
            await _loginService.SetRefeshToken(tokenString.ToString(), session.UserId);
            context.Response.Cookies.Append("JwtRefreshToken", jwtRefreshToken, cookie);
            // context.Session.SetString("JwtRefreshToken", jwtRefreshToken);
        }

    }

}
