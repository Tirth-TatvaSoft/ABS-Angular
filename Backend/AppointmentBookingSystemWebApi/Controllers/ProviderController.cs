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
public class ProviderController : ControllerBase
{
    private readonly IProviderService _providerService;
    private readonly IServiceService _serviceService;
    private readonly IHubContext<NotificationHub> _hubContext;

    public ProviderController(
        IServiceService serviceService,
        IProviderService providerService,
        IHubContext<NotificationHub> hubContext)
    {
        _serviceService = serviceService;
        _hubContext = hubContext;
        _providerService = providerService;
    }

    private int GetUserId() =>
        int.TryParse(User.FindFirst("UserId")?.Value, out var id) ? id : 0;

    [HttpGet("all")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetProviders()
    {
        ProviderResponse providerResponse = new()
        {
            Services = await _providerService.GetAllServices()
        };
        (providerResponse.Providers, int count) = await _providerService.GetProviders(new ProviderPagination(), 0);
        providerResponse.Pagination = _providerService.UpdatePageDetails(new ProviderPagination { Count = count });

        return Ok(providerResponse);
    }

    [HttpPost("get-providers")]
    [Authorize]
    public async Task<IActionResult> GetPagedProviders([FromBody] ProviderPagination page, [FromQuery] int serviceId)
    {
        ProviderResponse providerResponse = new()
        {
            Services = await _providerService.GetAllServices()
        };
        (providerResponse.Providers, page.Count) = await _providerService.GetProviders(page, serviceId);
        providerResponse.Pagination = _providerService.UpdatePageDetails(page);

        return Ok(providerResponse);
    }

    #region Assign Service

    [HttpGet("{providerId}/services")]
    [Authorize]
    public async Task<IActionResult> GetSubscribeService(int providerId)
    {
        if (providerId == 0) providerId = GetUserId();
        ProviderDTO provider = await _providerService.GetProviderDetails(providerId);

        return Ok(provider);
    }

    [HttpPut("assign-service")]
    [Authorize]
    public async Task<IActionResult> AssignService([FromBody] AssignServiceRequest request)
    {
        bool isUpdated = await _providerService.AssignService(request.ProviderId, request.SubscribeService);
        await _hubContext.Clients.User(request.ProviderId.ToString()).SendAsync("ServiceAssigned", request.ProviderId);

        var message = isUpdated
            ? string.Format(Constants.UPDATED, Constants.SERVICE)
            : Constants.CANNOT_UNSUBSCRIBE_SERVICE;

        return Ok(new { success = isUpdated, message });
    }

    public class AssignServiceRequest
    {
        public int ProviderId { get; set; }
        public List<int> SubscribeService { get; set; } = [];
    }

    #endregion

    #region Provider CRUD

    [HttpGet("{providerId}")]
    [Authorize]
    public async Task<IActionResult> GetProviderDetails(int providerId)
    {
        ProviderDTO provider = providerId != 0
            ? await _providerService.GetProviderDetails(providerId)
            : new ProviderDTO();

        return Ok(provider);
    }

    [HttpPut("edit")]
    [Authorize]
    public async Task<IActionResult> EditProvider([FromBody] ProviderDTO provider)
    {
        string result = await _providerService.EditProvider(provider);
        await _hubContext.Clients.All.SendAsync("Provider", "ProviderUpdated");

        return Ok(new { message = string.Format(Constants.UPDATED, Constants.PROVIDER) });
    }

    [HttpDelete("{providerId}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteProvider(int providerId)
    {
        bool result = await _providerService.DeleteProvider(providerId);
        string message = result
            ? string.Format(Constants.DELETED, Constants.SERVICE)
            : Constants.CANNOT_DELETE_PROVIDER;

        await _hubContext.Clients.User(providerId.ToString()).SendAsync("Provider", "ProviderUpdated");
        return Ok(new { success = result, message });
    }

    #endregion
}
