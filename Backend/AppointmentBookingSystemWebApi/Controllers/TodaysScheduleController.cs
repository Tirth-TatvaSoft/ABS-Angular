using AppointmentBookingSystemCore.ViewModels;
using AppointmentBookingSystemService.Interface;
using AppointmentBookingSystemWeb.Hub;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace AppointmentBookingSystemWebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodaysScheduleController(IHubContext<NotificationHub> hubContext, ITodaysScheduleService todaysScheduleService) : ControllerBase
{
    private readonly IHubContext<NotificationHub> _hubContext = hubContext;
    private readonly ITodaysScheduleService _todaysScheduleService = todaysScheduleService;

    [HttpGet("{providerId}/todays-schedule")]
    public async Task<IActionResult> GetTodaysSchedule(int providerId)
    {
        TodaysScheduleViewModel schedule = await _todaysScheduleService.GetTodaysSchedule(providerId);
        return Ok(schedule);
    }

    [HttpPost("{providerId}/set-schedule")]
    public async Task<IActionResult> SetTodaysSchedule(int providerId, TodaysScheduleRequest scheduleRequest)
    {
        bool result = await _todaysScheduleService.SetTodaysSchedule(providerId, scheduleRequest);
        if (result)
        {
            await _hubContext.Clients.All.SendAsync("Provider", "ProviderUpdated");
            return Ok(new { success = result, message = "Todays Schedule Updated Successfully" });
        }
        return BadRequest(new { success = result, message = "Failed to Update Todays Schedule" });
    }

    [HttpPost("set-breaks")]
    public async Task<IActionResult> SetTodaysBreaks(BreakViewModel providerBreak)
    {
        int result = await _todaysScheduleService.SetTodaysBreak(providerBreak);
        if (result > 0)
        {
            await _hubContext.Clients.All.SendAsync("Provider", "ProviderUpdated");
            return Ok(new { success = result, message = "Todays Breaks Updated Successfully", data = result });
        }
        return BadRequest(new { success = result, message = "Failed to Update Todays Breaks" });
    }

    [HttpDelete("delete-break/{breakId}")]
    public async Task<IActionResult> DeleteBreak(int breakId)
    {
        bool result = await _todaysScheduleService.DeleteTodaysBreak(breakId);
        if (result)
        {
            await _hubContext.Clients.All.SendAsync("Provider", "ProviderUpdated");
            return Ok(new { success = result, message = "Break Deleted Successfully" });
        }
        return BadRequest(new { success = result, message = "Failed to Delete Todays Break" });
    }
}
