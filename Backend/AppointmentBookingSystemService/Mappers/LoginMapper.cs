using AppointmentBookingSystemCore.Helper;
using AppointmentBookingSystemCore.Models;
using AppointmentBookingSystemCore.ViewModels;
using Riok.Mapperly.Abstractions;

namespace AppointmentBookingSystemService.Mappers;

[Mapper]
public partial class LoginMapper
{
    [MapperIgnoreSource(nameof(Users.AppointmentCustomers))]
    [MapperIgnoreSource(nameof(Users.AppointmentProviders))]
    [MapperIgnoreSource(nameof(Users.CreatedAt))]
    [MapperIgnoreSource(nameof(Users.HashPassword))]
    [MapperIgnoreSource(nameof(Users.Role))]
    [MapperIgnoreSource(nameof(Users.IsDeleted))]
    [MapperIgnoreSource(nameof(Users.ModifiedAt))]
    [MapperIgnoreSource(nameof(Users.ResetToken))]
    [MapperIgnoreSource(nameof(Users.RefreshTokens))]
    [MapperIgnoreSource(nameof(Users.ProviderServiceMappings))]
    [MapperIgnoreSource(nameof(Users.ProviderAvailabilities))]
    [MapperIgnoreTarget(nameof(ProfileDTO.IsAvailable))]
    public partial ProfileDTO MapUsersToProfile(Users user);

    [MapperIgnoreSource(nameof(Users.AppointmentCustomers))]
    [MapperIgnoreSource(nameof(Users.AppointmentProviders))]
    [MapperIgnoreSource(nameof(Users.CreatedAt))]
    [MapperIgnoreSource(nameof(Users.HashPassword))]
    [MapperIgnoreSource(nameof(Users.IsDeleted))]
    [MapperIgnoreSource(nameof(Users.ModifiedAt))]
    [MapperIgnoreSource(nameof(Users.ResetToken))]
    [MapperIgnoreSource(nameof(Users.RefreshTokens))]
    [MapperIgnoreSource(nameof(Users.ProviderServiceMappings))]
    [MapperIgnoreSource(nameof(Users.ProviderAvailabilities))]
    [MapperIgnoreSource(nameof(Users.PhoneNo))]
    public partial UserSession MapUsersToUSerSession(Users user);

    [MapValue(nameof(Users.IsDeleted), false)]
    [MapProperty(nameof(RegisterRequest.FullName), nameof(Users.Name))]
    [MapperIgnoreTarget(nameof(Users.ModifiedAt))]
    [MapperIgnoreTarget(nameof(Users.CreatedAt))]
    [MapperIgnoreTarget(nameof(Users.AppointmentCustomers))]
    [MapperIgnoreTarget(nameof(Users.AppointmentProviders))]
    [MapperIgnoreTarget(nameof(Users.HashPassword))]
    [MapperIgnoreTarget(nameof(Users.ProviderAvailabilities))]
    [MapperIgnoreTarget(nameof(Users.ProviderServiceMappings))]
    [MapperIgnoreTarget(nameof(Users.RefreshTokens))]
    [MapperIgnoreTarget(nameof(Users.ResetToken))]
    [MapperIgnoreTarget(nameof(Users.UserId))]
    public partial Users MapRegisterToUsers(RegisterRequest register);
}
