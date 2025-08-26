using AppointmentBookingSystemCore.ViewModels;
using AppointmentBookingSystemService.Interface;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentBookingSystemAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class FeedbackController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public FeedbackController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    // You can still keep this for link tracking if you want (e.g., email link preview)
    [HttpGet("{appointmentId}/form")]
    public IActionResult GetFeedbackForm(int appointmentId, [FromQuery] string token)
    {
        return Ok(new { appointmentId, token });
    }

    [HttpPost("submit")]
    public async Task<IActionResult> SetFeedback([FromBody] FeedbackRequest request)
    {
        await _bookingService.SetFeedback(request);
        return Ok(new { success = true });
    }
}


