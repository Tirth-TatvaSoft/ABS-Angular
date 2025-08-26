using System.Reflection.Metadata;
using AppointmentBookingSystemCore.Helper;
using AppointmentBookingSystemCore.Models;
using AppointmentBookingSystemCore.ViewModels;
using AppointmentBookingSystemRepository.Interface;
using AppointmentBookingSystemService.Interface;
using AppointmentBookingSystemService.Mappers;
using AutoMapper;

namespace AppointmentBookingSystemService.Implementation;

public class ServiceService : IServiceService
{
    private readonly IServiceRepo _serviceRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ServiceMapper _serviceMapper;

    public ServiceService(IServiceRepo serviceRepo, ServiceMapper serviceMapper, IUnitOfWork unitOfWork)
    {
        _serviceMapper = serviceMapper;
        _unitOfWork = unitOfWork;
        _serviceRepo = serviceRepo;
    }
    public async Task<bool> CheckExistingService(string name)
    {
        Service service = await _serviceRepo.GetServiceByName(name);
        return service != null;
    }

    #region  CRUD Service
    public async Task<string> AddEditService(ServiceDTO service)
    {
        Service serviceDb = _serviceMapper.MapDtoToService(service);
        serviceDb.IsDeleted = false;
        serviceDb.CreatedAt = DateTime.UtcNow;
        serviceDb.ModifiedAt = DateTime.UtcNow;
        if (service.ServiceId == 0) await _serviceRepo.AddService(serviceDb);
        else await _serviceRepo.EditService(serviceDb);
        return Constants.SUCCESS;
    }

    public async Task<bool> DeleteService(int serviceId)
    {
        bool isPendingService = await _serviceRepo.IsPendingService(serviceId);
        if (!isPendingService) await _serviceRepo.DeleteService(serviceId);
        return !isPendingService;
    }

    public async Task<ServiceDTO> GetServicesDetails(int serviceId)
    {
        Service serviceDb = await _serviceRepo.GetServiceById(serviceId);
        ServiceDTO service = _serviceMapper.MapServiceToDto(serviceDb);
        return service;
    }

    #endregion

    public async Task<(List<ServiceDTO>, int)> GetServices(Pagination page)
    {
        (List<Service> dbuser, page.Count) = await _serviceRepo.GetServices(page.PageNo, page.PageSize, page.Search, page.SortColumn, page.CurrOrder);
        List<Service> ss = await _unitOfWork.Service.GetAllAsync();
        List<ServiceDTO> services = new();
        foreach (Service s in dbuser)
        {
            ServiceDTO service = _serviceMapper.MapServiceToDto(s);
            service.Duration = s.Duration.TotalMinutes;
            service.Providers = s.ProviderServiceMappings.Count;
            services.Add(service);
        }
        return (services, page.Count);
    }

    public async Task<(List<ServiceDTO>, int)> GetServicesByProvider(int providerId, Pagination page)
    {
        (List<ProviderServiceMapping> servicesDb, int count) = await _serviceRepo.GetServiceByProviderId(providerId, page.PageNo, page.PageSize, page.Search, page.SortColumn, page.CurrOrder);
        List<ServiceDTO> services = [];
        foreach (ProviderServiceMapping s in servicesDb)
        {
            services.Add(new ServiceDTO()
            {
                Description = s.Services.Description,
                Duration = s.Services.Duration.TotalMinutes,
                Name = s.Services.Name,
                Price = s.Services.Price,
                ServiceId = s.ServiceId,
            });
        }
        return (services, count);
    }

    public Pagination UpdatePageDetails(Pagination p)
    {

        p.MaxPage = (int)Math.Ceiling((double)p.Count / p.PageSize);
        p.Start = p.PageNo * p.PageSize + 1;
        p.End = (((p.PageNo * p.PageSize) + p.PageSize) >= p.Count) ? p.Count : (p.PageNo * p.PageSize) + p.PageSize;
        return p;


    }

}
