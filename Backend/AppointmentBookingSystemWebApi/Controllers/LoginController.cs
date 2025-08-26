using Microsoft.AspNetCore.Mvc;
using AppointmentBookingSystemCore.ViewModels;
using AppointmentBookingSystemService.Interface;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.Cookies;
using AppointmentBookingSystemWeb.Hub;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using AppointmentBookingSystemCore.Helper;
using Microsoft.AspNetCore.Authorization;
using AspNetCoreHero.ToastNotification.Helpers;
using System.Threading.Tasks;

namespace AppointmentBookingSystemAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LoginController(
    IHubContext<NotificationHub> hubContext,
    ILoginService loginService,
    IConfiguration configuration) : ControllerBase
{
    private readonly ILoginService _loginService = loginService;
    private readonly string _secretKey = configuration["JwtSettings:SecretKey"]!;
    private readonly IHubContext<NotificationHub> _hubContext = hubContext;

    [HttpGet("CheckExistingEmail")]
    public async Task<IActionResult> CheckExistingEmail([FromQuery] string email)
    {
        bool isEmailExist = await _loginService.CheckExistingEmail(email);
        return Ok(isEmailExist);
    }

    [HttpPost("SignIn")]
    public async Task<IActionResult> SignIn([FromBody] LoginRequest login)
    {
        if (!ModelState.IsValid)
            return BadRequest("Invalid input");

        bool result = await _loginService.SignIn(login);
        if (result)
        {
            UserSession session = await _loginService.GetUserSession(login.Email);
            var response = new AuthResponse
            {
                Id = session.UserId,
                Email = session.Email,
                Name = session.Name,
                Role = session.Role,
                Token = GenerateJwtToken(session.Role, session.Email, session.UserId, 1),
                RefreshToken = login.RememberMe ? GenerateJwtToken(session.Role, session.Email, session.UserId, 7) : string.Empty
            };
            return Ok(response);
        }

        return Unauthorized("Invalid credentials");
    }

    [HttpGet("start-google")]
    public IActionResult SignInWithGoogle()
    {
        var redirectUrl = Url.Action(nameof(ExternalLoginCallback), "Login");
        var properties = new AuthenticationProperties { RedirectUri = redirectUrl };
        return Challenge(properties, GoogleDefaults.AuthenticationScheme);
    }

    [HttpGet("ExternalLoginCallback")]
    public async Task<IActionResult> ExternalLoginCallback()
    {
        var result = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        var claims = result.Principal?.Identities.FirstOrDefault()?.Claims;

        var email = claims?.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
        var name = claims?.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value;

        bool userExist = await _loginService.CheckExistingEmail(email);
        if (!userExist)
        {
            RegisterRequest register = new()
            {
                Email = email,
                FullName = name,
                Role = "Customer",
            };
            return await Register(register);
        }
        UserSession session = await _loginService.GetUserSession(email);
        var response = new AuthResponse
        {
            Id = session.UserId,
            Email = session.Email,
            Role = session.Role,
            Token = GenerateJwtToken(session.Role, session.Email, session.UserId, 1),
            RefreshToken = string.Empty
        };
        return Ok(response);
    }

    [HttpPost("Register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest register)
    {
        if (!ModelState.IsValid)
            return BadRequest("Invalid registration input");

        bool result = await _loginService.Register(register);
        if (result)
        {
            await _hubContext.Clients.All.SendAsync("Dashboard", "Register");
            return Ok("Registered successfully".ToJson());
        }

        return BadRequest("Invalid or existing email".ToJson());
    }

    [HttpPut("SendResetLink")]
    public async Task<IActionResult> SendLink([FromBody] ForgotPasswordRequest forgotPasswordRequest)
    {
        bool result = await _loginService.SendLink(forgotPasswordRequest.Email);
        if (result) return Ok(new { success = true, merssage = "Reset link sent" });
        return Ok(new { success = false, merssage = "User does not exist" });
    }

    [HttpGet("ResetPassword")]
    public async Task<IActionResult> GetResetPassword([FromQuery] string email, [FromQuery] string token)
    {
        ResetRequest user = await _loginService.ValidateLink(email, token);
        if (string.IsNullOrWhiteSpace(user.Email) || string.IsNullOrWhiteSpace(user.Token))
            return BadRequest("Link expired");

        return Ok(user);
    }

    [HttpPost("ResetPassword")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetRequest user)
    {
        bool result = await _loginService.ResetPassword(user);
        if (result)
            return Ok(new { success = true, message = "Password updated" });
        return BadRequest(new { success = false, message = "Invalid credentials" });
    }

    [HttpPost("refresh-token")]
    public IActionResult RefreshToken([FromBody] string refreshToken)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_secretKey);
        try
        {
            tokenHandler.ValidateToken(refreshToken, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = false,
                ValidateAudience = false,
                ClockSkew = TimeSpan.Zero
            }, out SecurityToken validatedToken);

            var jwtToken = (JwtSecurityToken)validatedToken;
            var email = jwtToken.Claims.First(x => x.Type == ClaimTypes.Email).Value;
            var role = jwtToken.Claims.First(x => x.Type == ClaimTypes.Role).Value;
            var userId = jwtToken.Claims.First(x => x.Type == ClaimTypes.NameIdentifier).Value;

            // Now issue new access token and refresh token
            var newAccessToken = GenerateJwtToken(email, role, Int32.Parse(userId), 1);
            var newRefreshToken = GenerateJwtToken(email, role, Int32.Parse(userId), 7);

            return Ok(new AuthResponse
            {
                Email = email,
                Role = role,
                Token = newAccessToken,
                RefreshToken = newRefreshToken
            });
        }
        catch
        {
            return Unauthorized("Invalid refresh token");
        }
    }

    [HttpPost("access-token")]
    public IActionResult AccessToken([FromBody] string accessToken)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_secretKey);
        try
        {
            tokenHandler.ValidateToken(accessToken, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = false,
                ValidateAudience = false,
                ClockSkew = TimeSpan.Zero
            }, out SecurityToken validatedToken);

            var jwtToken = (JwtSecurityToken)validatedToken;

            return Ok(new { message = "Valid Access Token" });
        }
        catch
        {
            return Unauthorized("Invalid access token");
        }
    }

    [HttpGet("get-sesison")]
    public async Task<IActionResult> GetSession([FromQuery] string email)
    {
        UserSession session = await _loginService.GetUserSession(email);
        return Ok(session);
    }

    private string GenerateJwtToken(string role, string email, int userId, int expiryDays)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(_secretKey);
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Role, role),
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),

        };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddDays(expiryDays),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        string tokenString = tokenHandler.WriteToken(token);

        return tokenString;
    }

    [HttpGet("hand-shake")]
    [Authorize]
    public IActionResult HandShake()
    {
        return Ok("true");
    }
    public class ForgotPasswordRequest
    {
        public string Email { get; set; }
    }
}
