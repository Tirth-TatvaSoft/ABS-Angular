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
public class BookingController(
    IHubContext<NotificationHub> hubContext,
    IProviderService providerService,
    IBookingService bookingService) : ControllerBase
{
    private readonly IHubContext<NotificationHub> _hubContext = hubContext;
    private readonly IBookingService _bookingService = bookingService;
    private readonly IProviderService _providerService = providerService;

    [HttpGet("appointment-parameter/{appointmentId}")]
    [Authorize]
    public async Task<IActionResult> GetBookingForm(int appointmentId = 0)
    {
        if (appointmentId == 0)
            return Ok(new BookingParameter());

        BookingParameter booking = await _bookingService.GetAppointment(appointmentId);
        return Ok(booking);
    }

    #region Get Booking Data

    [HttpPost("providers")]
    // [Authorize]
    public async Task<IActionResult> GetServiceProviders(
        [FromBody] BookingParameter request)
    {
        request.Date = DateTime.SpecifyKind(request.Date!.Value, DateTimeKind.Unspecified);
        List<BookingRequest> providers = await _bookingService.GetServiceProviders(request);
        return Ok(providers);
    }

    [HttpPost("slots")]
    [Authorize]
    public async Task<IActionResult> GetServiceSlots(
        [FromBody] BookingParameter request,
        [FromQuery] int providerId)
    {
        request.Date = DateTime.SpecifyKind(request.Date!.Value, DateTimeKind.Unspecified);
        List<ServiceSlotRequest> slots = await _bookingService.GetServiceProviderSlots(request, providerId);
        return Ok(slots);
    }

    #endregion

    #region Book / Reschedule / Cancel / Complete

    [HttpPost("book")]
    [Authorize]
    public async Task<IActionResult> BookAppointment([FromBody] BookingRequestPayload payload)
    {
        payload.AppointmentDate = DateTime.SpecifyKind(payload.AppointmentDate, DateTimeKind.Unspecified);
        bool isBooked = await _bookingService.BookAppointment(payload);

        if (isBooked)
        {
            await _hubContext.Clients.User(payload.CustomerId.ToString()).SendAsync("AppointmentBook", payload.CustomerId);
            await _hubContext.Clients.All.SendAsync("AppointmentBook", payload.AppointmentProvider);
            await _hubContext.Clients.All.SendAsync("Dashboard", "NewAppointment");
        }

        return Ok(new
        {
            success = isBooked,
            message = isBooked ? Constants.BOOKED_SUCCESS : Constants.CANNOT_BOOK_APPOINTMENT
        });
    }

    [HttpPost("reschedule")]
    [Authorize]
    public async Task<IActionResult> RescheduleAppointment([FromBody] ReschedulePayload payload)
    {
        payload.BookingParameter.Date = DateTime.SpecifyKind(payload.BookingParameter.Date!.Value, DateTimeKind.Unspecified);
        int previousProvider = await _bookingService.RescheduleAppointment(
            payload.BookingParameter,
            payload.AppointmentProvider,
            payload.CustomerId);
        if (previousProvider != payload.AppointmentProvider)
        {
            await _hubContext.Clients.User(previousProvider.ToString()).SendAsync("AppointmentBook", previousProvider);
        }
        await _hubContext.Clients.User(payload.CustomerId.ToString()).SendAsync("AppointmentBook", payload.CustomerId);
        await _hubContext.Clients.User(payload.AppointmentProvider.ToString()).SendAsync("AppointmentBook", payload.AppointmentProvider);
        await _hubContext.Clients.All.SendAsync("Dashboard", "CompleteAppointment");

        return Ok(new { success = true, message = Constants.RESCHEDULE_SUCCESS });
    }

    [HttpDelete("cancel/{appointmentId}")]
    [Authorize]
    public async Task<IActionResult> CancelAppointment(int appointmentId, [FromQuery] int customerId)
    {
        int providerId = await _bookingService.CancelAppointment(appointmentId);
        await _hubContext.Clients.User(customerId.ToString()).SendAsync("AppointmentBook", customerId);
        await _hubContext.Clients.User(providerId.ToString()).SendAsync("AppointmentBook", providerId);
        await _hubContext.Clients.All.SendAsync("Dashboard", "CancelAppointment");

        return Ok(new { success = true, message = Constants.CANCELLED_SUCCESS });
    }

    [HttpPut("complete/{appointmentId}")]
    [Authorize]
    public async Task<IActionResult> CompleteAppointment(int appointmentId)
    {
        (int customerId, int providerId) = await _bookingService.CompleteAppointment(appointmentId);
        await _hubContext.Clients.User(providerId.ToString()).SendAsync("AppointmentBook", providerId);
        await _hubContext.Clients.User(customerId.ToString()).SendAsync("AppointmentBook", customerId);
        await _hubContext.Clients.All.SendAsync("Dashboard", "CompleteAppointment");

        return Ok(new { success = true, message = Constants.COMPLETED_SUCCESS });
    }

    #endregion
}
