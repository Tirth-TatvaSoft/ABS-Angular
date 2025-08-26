using AppointmentBookingSystemCore.Helper;
using AppointmentBookingSystemCore.ViewModels;
using AppointmentBookingSystemService.Interface;
using AppointmentBookingSystemWeb.Hub;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace AppointmentBookingSystemAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MyServiceController : ControllerBase
{
    private readonly IServiceService _serviceService;
    private readonly IHubContext<NotificationHub> _hubContext;

    public MyServiceController(IServiceService serviceService, IHubContext<NotificationHub> hubContext)
    {
        _serviceService = serviceService;
        _hubContext = hubContext;
    }

    // private int GetUserId() =>
    //     int.TryParse(User.FindFirst("UserId")?.Value, out var id) ? id : 0;

    [HttpPost("my-services")]
    [Authorize(Roles = "Service Provider")]
    public async Task<IActionResult> GetMyServices([FromBody] Pagination pagination, [FromQuery] int userId)
    {

        (List<ServiceDTO> services, pagination.Count) = await _serviceService.GetServicesByProvider(userId, pagination);
        pagination = _serviceService.UpdatePageDetails(pagination);

        return Ok(new { services, pagination });
    }

    [HttpPost("paged/{userId}")]
    [Authorize]
    public async Task<IActionResult> GetMyServiceTable(int userId, [FromBody] Pagination pagination)
    {

        (List<ServiceDTO> services, pagination.Count) = await _serviceService.GetServicesByProvider(userId, pagination);
        var updatedPagination = _serviceService.UpdatePageDetails(pagination);

        return Ok(new { services, pagination = updatedPagination });
    }
}
