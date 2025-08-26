using AppointmentBookingSystemCore.Helper;
using AppointmentBookingSystemCore.ViewModels;
using AppointmentBookingSystemService.Interface;
using AppointmentBookingSystemWeb.Hub;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Diagnostics;

namespace AppointmentBookingSystemAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DashboardController : ControllerBase
{
    private readonly ILoginService _loginService;
    private readonly IDashboardService _dashboardService;
    private readonly ISessionService _sessionService;
    private readonly IHubContext<NotificationHub> _hubContext;


    public DashboardController(
        ILoginService loginService,
        ISessionService sessionService,
        IDashboardService dashboardService,
        IHubContext<NotificationHub> hubContext)
    {
        _hubContext = hubContext;
        _dashboardService = dashboardService;
        _loginService = loginService;
        _sessionService = sessionService;
    }

    [HttpGet("summary")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetDashboard([FromQuery] string dateRange = "All")
    {
        var dashboard = await _dashboardService.GetDashboardData(dateRange);
        return Ok(dashboard);
    }

    [HttpGet("summary-partial")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetDashboardPartial([FromQuery] string dateRange = "All")
    {
        var dashboard = await _dashboardService.GetDashboardData(dateRange);
        return Ok(dashboard); // No partial views in API
    }

    #region Update Profile

    [HttpGet("profile/{userId}")]
    [Authorize]
    public async Task<IActionResult> GetUserProfile(int userId)
    {
        ProfileDTO profile = await _loginService.GetUserDetails(userId);
        return Ok(profile);
    }

    [HttpPut("profile")]
    [Authorize]
    public async Task<IActionResult> UpdateUserProfile([FromForm] ProfileDTO profile)
    {
        bool isUpdated = await _loginService.UpdateProfile(profile);

        string message = isUpdated
            ? string.Format(Constants.UPDATED, Constants.PROFILE)
            : Constants.CANNOT_OFF_AVAILABLE;
        await _hubContext.Clients.User(profile.UserId.ToString()).SendAsync("session", "SessionUpdated");
        return Ok(new { success = isUpdated, message });
    }

    #endregion

    #region Change Password

    [HttpPost("{userId}/change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword(int userId, [FromBody] ChangePasswordRequest credentials)
    {
        bool isChanged = await _loginService.ChangePassword(credentials, userId);

        string message = isChanged
            ? string.Format(Constants.UPDATED, Constants.PASSWORD)
            : Constants.INVALID_CREDENTIALS;

        return Ok(new { success = isChanged, message });
    }

    #endregion

    [HttpGet("error")]
    public IActionResult Error()
    {
        return Problem(
            detail: "An error occurred.",
            instance: HttpContext.TraceIdentifier,
            title: "Unhandled Exception",
            statusCode: 500
        );
    }
}
