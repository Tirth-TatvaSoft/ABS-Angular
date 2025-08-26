using AppointmentBookingSystemCore.Models;
using AppointmentBookingSystemCore.ViewModels;
using Riok.Mapperly.Abstractions;
namespace AppointmentBookingSystemService.mappers;

[Mapper]
public partial class ProviderMapper
{
    [MapperIgnoreSource(nameof(Users.HashPassword))]
    [MapperIgnoreSource(nameof(Users.ResetToken))]
    [MapperIgnoreSource(nameof(Users.Role))]
    [MapperIgnoreSource(nameof(Users.IsDeleted))]
    [MapperIgnoreSource(nameof(Users.CreatedAt))]
    [MapperIgnoreSource(nameof(Users.ModifiedAt))]
    [MapperIgnoreSource(nameof(Users.RefreshTokens))]
    [MapperIgnoreSource(nameof(Users.ProviderAvailabilities))]
    [MapperIgnoreSource(nameof(Users.AppointmentProviders))]
    [MapperIgnoreSource(nameof(Users.AppointmentCustomers))]
    [MapperIgnoreSource(nameof(Users.ProviderBreaks))]
    [MapperIgnoreTarget(nameof(ProviderDTO.IsAvailable))]
    [MapperIgnoreTarget(nameof(ProviderDTO.IsRecurring))]
    [MapperIgnoreTarget(nameof(ProviderDTO.StartTime))]
    [MapperIgnoreTarget(nameof(ProviderDTO.EndTime))]
    [MapperIgnoreTarget(nameof(ProviderDTO.DaysOfWeek))]
    [MapperIgnoreTarget(nameof(ProviderDTO.ProviderAvailabilityId))]
    [MapProperty(nameof(Users.UserId), nameof(ProviderDTO.ProviderId))]
    [MapProperty(nameof(Users.ProviderServiceMappings), nameof(ProviderDTO.Services))]
    private partial ProviderDTO MapUsersToProviderInternal(Users provider);

    public ProviderDTO MapUsersToProvider(Users provider)
    {
        var result = MapUsersToProviderInternal(provider);
        
        var availability = provider.ProviderAvailabilities?.FirstOrDefault();
        if (availability is not null)
        {
            result.ProviderAvailabilityId = availability.AvailabilityId;
            result.IsRecurring = availability.IsRecurring;
            result.StartTime = availability.StartTime;
            result.EndTime = availability.EndTime;
            result.IsAvailable = availability.IsAvailable;
            result.DaysOfWeek = availability.WorkingDayMappings?
                .Select(a => a.WeekDay)
                .ToList() ?? [];
        }

        return result;
    }
    private static List<int> MapServices(ICollection<ProviderServiceMapping> providerServiceMappings)
    {
        return providerServiceMappings?.Select(m => m.ServiceId).ToList() ?? [];
    }

    [MapperIgnoreTarget(nameof(Users.HashPassword))]
    [MapperIgnoreTarget(nameof(Users.ResetToken))]
    [MapperIgnoreTarget(nameof(Users.Role))]
    [MapperIgnoreTarget(nameof(Users.IsDeleted))]
    [MapperIgnoreTarget(nameof(Users.CreatedAt))]
    [MapperIgnoreTarget(nameof(Users.ModifiedAt))]
    [MapperIgnoreTarget(nameof(Users.RefreshTokens))]
    [MapperIgnoreTarget(nameof(Users.ProviderAvailabilities))]
    [MapperIgnoreTarget(nameof(Users.ProviderServiceMappings))]
    [MapperIgnoreTarget(nameof(Users.AppointmentProviders))]
    [MapperIgnoreTarget(nameof(Users.AppointmentCustomers))]
    [MapperIgnoreTarget(nameof(Users.ProviderBreaks))]
    [MapProperty(nameof(ProviderDTO.ProviderId), nameof(Users.UserId))]
    [MapperIgnoreSource(nameof(ProviderDTO.IsAvailable))]
    [MapperIgnoreSource(nameof(ProviderDTO.IsRecurring))]
    [MapperIgnoreSource(nameof(ProviderDTO.StartTime))]
    [MapperIgnoreSource(nameof(ProviderDTO.EndTime))]
    [MapperIgnoreSource(nameof(ProviderDTO.Services))]
    [MapperIgnoreSource(nameof(ProviderDTO.DaysOfWeek))]
    [MapperIgnoreSource(nameof(ProviderDTO.ProviderAvailabilityId))]
    public partial Users MapProivderToUsers(ProviderDTO provider);
}
