using AppointmentBookingSystemCore.Helper;
using AppointmentBookingSystemCore.ViewModels;
using AppointmentBookingSystemService.Interface;
using AppointmentBookingSystemWeb.Hub;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;

namespace AppointmentBookingSystemAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ServiceController(IServiceService serviceService, IHubContext<NotificationHub> hubContext, IProviderService providerService) : ControllerBase
{
    private readonly IServiceService _serviceService = serviceService;
    private readonly IProviderService _providerService = providerService;

    private readonly IHubContext<NotificationHub> _hubContext = hubContext;

    [HttpGet("service-list")]
    [Authorize]
    public async Task<IActionResult> GetServicesList()
    {
        List<SelectListItem> services = await _providerService.GetAllServices();
        return Ok(services);
    }
    [HttpPost("services")]
    [Authorize]
    public async Task<IActionResult> GetAll([FromBody] Pagination pagination)
    {
        if (!ModelState.IsValid)
            return BadRequest("Invalid input");

        ServiceResponse serviceResponse = new();
        (serviceResponse.Services, pagination.Count) = await _serviceService.GetServices(pagination);
        serviceResponse.Pagination = _serviceService.UpdatePageDetails(pagination);

        return Ok(serviceResponse);
    }

    [HttpGet("CheckExistingName")]
    public async Task<IActionResult> CheckExistingName([FromQuery] string name)
    {
        bool isExist = await _serviceService.CheckExistingService(name.Trim());
        return Ok(!isExist);
    }

    [HttpPost("paged")]
    [Authorize]
    public async Task<IActionResult> GetPagedTable([FromBody] Pagination page)
    {
        if (!ModelState.IsValid)
            return BadRequest("Invalid request");

        ServiceResponse serviceResponse = new();
        (serviceResponse.Services, page.Count) = await _serviceService.GetServices(page);
        serviceResponse.Pagination = _serviceService.UpdatePageDetails(page);

        return Ok(serviceResponse);
    }

    #region CRUD

    [HttpGet("{serviceId}")]
    [Authorize]
    public async Task<IActionResult> GetServiceDetails(int serviceId)
    {
        if (!ModelState.IsValid)
            return BadRequest("Invalid input");

        ServiceDTO service = (serviceId != 0)
            ? await _serviceService.GetServicesDetails(serviceId)
            : new ServiceDTO();

        return Ok(service);
    }

    [HttpPost("add-edit")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AddEditService([FromBody] ServiceDTO service)
    {

        string result = await _serviceService.AddEditService(service);
        await _hubContext.Clients.All.SendAsync("Service", "ServiceAddUpdated");

        string message = string.Format(
            (service.ServiceId == 0) ? Constants.ADDED : Constants.UPDATED,
            Constants.SERVICE
        );

        return Ok(new { message });
    }

    [HttpDelete("{serviceId}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteService(int serviceId)
    {
        bool isDeleted = await _serviceService.DeleteService(serviceId);
        await _hubContext.Clients.All.SendAsync("Service", "ServiceAddUpdated");

        string message = !isDeleted
            ? Constants.CANNOT_DELETE_SERVICE
            : string.Format(Constants.DELETED, Constants.SERVICE);

        return Ok(new { success = isDeleted, message });
    }

    #endregion
}
