using AppointmentBookingSystemCore.Helper;
using AppointmentBookingSystemCore.Models;
using AppointmentBookingSystemCore.ViewModels;
using AppointmentBookingSystemRepository.Interface;
using AppointmentBookingSystemService.Interface;
using AppointmentBookingSystemService.mappers;
using AppointmentBookingSystemService.Mappers;
using AutoMapper;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AppointmentBookingSystemService.Implementation;

public class ProviderService : IProviderService
{
    private readonly IProviderRepo _providerRepo;
    private readonly IServiceRepo _serviceRepo;
    private readonly ProviderMapper _providerMapper;
    private readonly ServiceMapper _serviceMapper;

    public ProviderService(IProviderRepo providerRepo, ProviderMapper providerMapper, ServiceMapper serviceMapper, IServiceRepo serviceRepo)
    {
        _serviceRepo = serviceRepo;
        _providerRepo = providerRepo;
        _providerMapper = providerMapper;
        _serviceMapper = serviceMapper;
    }

    #region Assign Provider
    public async Task<bool> AssignService(int providerId, List<int> subscribeService)
    {
        List<Appointments> pendingAppointmetsOfProvider = await _providerRepo.GetPendingAppointments(providerId);
        if (pendingAppointmetsOfProvider != null)
        {
            foreach (Appointments app in pendingAppointmetsOfProvider)
            {
                if (!subscribeService.Any(serviceId => serviceId == app.ServiceId))
                {
                    bool isBookedForService = await _providerRepo.IsBookedForService(app.ServiceId);
                    if (isBookedForService)
                    {
                        return !isBookedForService;
                    }
                }
            }
        }
        List<ProviderServiceMapping> mappings = new();
        foreach (int serviceId in subscribeService)
        {
            mappings.Add(new ProviderServiceMapping()
            {
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false,
                ProviderId = providerId,
                ModifiedAt = DateTime.UtcNow,
                ServiceId = serviceId,
            });
        }
        await _providerRepo.UpdateProviderSubscribe(mappings, providerId);
        return true;
    }

    #endregion

    #region CRUD Provider

    public async Task<ProviderDTO> GetProviderDetails(int providerId)
    {
        Users providerDb = await _providerRepo.GetProviderById(providerId);
        ProviderDTO provider = _providerMapper.MapUsersToProvider(providerDb);
        return provider;
    }

    public async Task<bool> DeleteProvider(int providerId)
    {
        bool isDeleteable = await _providerRepo.IsDeletable(providerId);
        if (isDeleteable)
        {
            await _providerRepo.DeleteProviderServiceMapping(providerId);
            await _providerRepo.DeleteProvider(providerId);
        }
        return isDeleteable;
    }

    public async Task<string> EditProvider(ProviderDTO provider)
    {
        Users providerDetails = await _providerRepo.GetProviderById(provider.ProviderId);
        providerDetails.Name = provider.Name;
        providerDetails.PhoneNo = provider.PhoneNo;
        providerDetails.ModifiedAt = DateTime.UtcNow;
        await _providerRepo.EditProvider(providerDetails);

        ProviderAvailability providerAvailabilityDb = await _providerRepo.GetProviderAvaibility(provider.ProviderId);
        if (providerAvailabilityDb != null)
        {
            providerAvailabilityDb.EndTime = (TimeOnly)provider.EndTime;
            providerAvailabilityDb.StartTime = (TimeOnly)provider.StartTime;
            providerAvailabilityDb.IsAvailable = provider.IsAvailable;
            providerAvailabilityDb.IsRecurring = (provider.DaysOfWeek.Count > 0) ? provider.IsRecurring : false;
            providerAvailabilityDb.ModifiedAt = DateTime.UtcNow;
            await _providerRepo.UpdateProviderAvaibility(providerAvailabilityDb);
        }
        else
        {
            ProviderAvailability providerAvailability = new ProviderAvailability
            {
                CreatedAt = DateTime.UtcNow,
                EndTime = (TimeOnly)provider.EndTime,
                IsAvailable = provider.IsAvailable,
                IsRecurring = (provider.DaysOfWeek.Count > 0) ? provider.IsRecurring : false,
                ProviderId = provider.ProviderId,
                StartTime = (TimeOnly)provider.StartTime,
                IsDeleted = false,
                ModifiedAt = DateTime.UtcNow,
            };
            providerAvailabilityDb.AvailabilityId = await _providerRepo.AddProviderAvailibility(providerAvailability);
        }
        await _providerRepo.DeleteProviderRecurringMapping(providerAvailabilityDb.AvailabilityId);

        List<WorkingDayMapping> workingDayMappingDb = [];
        if (providerAvailabilityDb.IsRecurring)
        {
            foreach (string day in provider.DaysOfWeek)
            {
                workingDayMappingDb.Add(new WorkingDayMapping()
                {
                    ProviderAvailabilityId = providerAvailabilityDb.AvailabilityId,
                    CreatedAt = DateTime.UtcNow,
                    ModifiedAt = DateTime.UtcNow,
                    IsDeleted = false,
                    WeekDay = day
                });
            }
            await _providerRepo.AddRecurringDaysMapping(workingDayMappingDb);
        }
        return Constants.SUCCESS;

    }

    #endregion

    public async Task<List<SelectListItem>> GetAllServices()
    {
        (List<Service> servicesDb, int count) = await _serviceRepo.GetServices(0, 0, "", "", "");
        List<SelectListItem> services = servicesDb.Select(e => new SelectListItem
        {
            Text = e.Name,
            Value = e.ServiceId.ToString()
        }).ToList();
        return services;
    }

    public async Task<List<ServiceDTO>> GetAllServicesId()
    {
        (List<Service> dbuser, int count) = await _serviceRepo.GetServices(0, 0, "", "", "");
        List<ServiceDTO> services = new();
        foreach (Service s in dbuser)
        {
            ServiceDTO service = _serviceMapper.MapServiceToDto(s);
            service.Providers = s.ProviderServiceMappings.Count;
            services.Add(service);
        }
        return services;
    }

    public async Task<(List<ProviderDTO>, int)> GetProviders(ProviderPagination page, int serviceId)
    {
        (List<Users> dbuser, page.Count) = await _providerRepo.GetProviders(page.PageNo, page.PageSize, page.Search, page.SortColumn, page.CurrOrder, serviceId);
        List<ProviderDTO> providers = new();
        foreach (Users u in dbuser)
        {
            ProviderDTO provider = _providerMapper.MapUsersToProvider(u);
            providers.Add(provider);
        }
        return (providers, page.Count);
    }

    public ProviderPagination UpdatePageDetails(ProviderPagination p)
    {
        p.MaxPage = (int)Math.Ceiling((double)p.Count / p.PageSize);
        p.Start = p.PageNo * p.PageSize + 1;
        p.End = (((p.PageNo * p.PageSize) + p.PageSize) >= p.Count) ? p.Count : (p.PageNo * p.PageSize) + p.PageSize;
        return p;

    }

}
