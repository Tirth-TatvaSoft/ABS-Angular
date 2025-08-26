using Microsoft.AspNetCore.Http;

namespace AppointmentBookingSystemService.Interface;

public interface ISessionService
{
    Task SetSessionCookie(HttpContext context, string email, bool rememberMe);

}
