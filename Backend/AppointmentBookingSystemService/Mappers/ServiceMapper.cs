using AppointmentBookingSystemCore.Models;
using AppointmentBookingSystemCore.ViewModels;
using Riok.Mapperly.Abstractions;

namespace AppointmentBookingSystemService.Mappers;

[Mapper]
public partial class ServiceMapper
{
    [MapperIgnoreSource(nameof(Service.IsDeleted))]
    [MapperIgnoreSource(nameof(Service.CreatedAt))]
    [MapperIgnoreSource(nameof(Service.ModifiedAt))]
    [MapperIgnoreSource(nameof(Service.ProviderServiceMappings))]
    [MapperIgnoreSource(nameof(Service.ProviderServiceMappings))]
    [MapperIgnoreSource(nameof(Service.Serivces))]
    [MapperIgnoreTarget(nameof(ServiceDTO.Providers))]
    [MapProperty(nameof(Service.Duration.TotalMinutes), nameof(ServiceDTO.Duration))]
    public partial ServiceDTO MapServiceToDto(Service service);

    private TimeSpan MapDuration(double minutes)
        => TimeSpan.FromMinutes(minutes);

    [MapValue(nameof(Service.IsDeleted), false)]
    [MapperIgnoreTarget(nameof(Service.ProviderServiceMappings))]
    [MapperIgnoreTarget(nameof(Service.Serivces))]
    [MapperIgnoreTarget(nameof(Service.CreatedAt))]
    [MapperIgnoreTarget(nameof(Service.ModifiedAt))]
    [MapperIgnoreSource(nameof(ServiceDTO.Providers))]
    // [MapProperty(nameof(ServiceDTO.Duration), nameof(Service.Duration))]
    public partial Service MapDtoToService(ServiceDTO serviceDTO);
}
