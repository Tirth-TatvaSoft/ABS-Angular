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
public class CustomerController : ControllerBase
{
    private readonly ICustomerService _customerService;
    private readonly IHubContext<NotificationHub> _hubContext;

    public CustomerController(ICustomerService customerService, IHubContext<NotificationHub> hubContext)
    {
        _customerService = customerService;
        _hubContext = hubContext;
    }

    [HttpPost("bookings")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> GetMyBookings([FromBody] Pagination pagination, [FromQuery] int customerId)
    {
        (List<ShowMyBooking> bookings, pagination.Count) = await _customerService.GetBookingsByCustomerId(pagination, customerId);
        Pagination updatedPage = _customerService.UpdatePageDetails(pagination);

        return Ok(new { bookings = bookings, pagination = updatedPage });
    }

}
