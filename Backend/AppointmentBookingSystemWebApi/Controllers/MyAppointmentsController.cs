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
public class MyAppointmentsController(
    IHubContext<NotificationHub> hubContext,
    ICustomerService customerService) : ControllerBase
{
    private readonly ICustomerService _customerService = customerService;
    private readonly IHubContext<NotificationHub> _hubContext = hubContext;

    [HttpGet("list/{userId}")]
    [Authorize(Roles = "Service Provider")]
    public async Task<IActionResult> GetMyAppointments(int userId, [FromQuery] string dateFilter = "All")
    {

        Pagination pagination = new()
        {
            SortColumn = "Status",
            CurrOrder = "desc"
        };

        (List<ShowMyBooking> appointments, int count) = await _customerService.GetBookingsByProviderId(pagination, userId, dateFilter);

        pagination = _customerService.UpdatePageDetails(new Pagination { Count = count });

        return Ok(new { appointments, pagination });
    }

    [HttpPost("my-appointments")]
    [Authorize(Roles = "Service Provider")]
    public async Task<IActionResult> GetPagedAppointments([FromBody] GetAppointmentsRequest request)
    {
        (List<ShowMyBooking> appointments, request.Pagination.Count) =
            await _customerService.GetBookingsByProviderId(request.Pagination, request.ProviderId, request.DateFilter);

        var updatedPagination = _customerService.UpdatePageDetails(request.Pagination);

        return Ok(new { appointments = appointments, pagination = updatedPagination });
    }
}

public class GetAppointmentsRequest
{
    public Pagination Pagination { get; set; } = new();
    public string DateFilter { get; set; } = "All";
    public int ProviderId { get; set; }
}
