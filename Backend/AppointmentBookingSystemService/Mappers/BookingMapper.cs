using AppointmentBookingSystemCore.Models;
using AppointmentBookingSystemCore.ViewModels;
using Riok.Mapperly.Abstractions;

namespace AppointmentBookingSystemService.Mappers;

[Mapper]
public partial class BookingMapper
{
    [MapperIgnoreSource(nameof(ProviderAvailability.CreatedAt))]
    [MapperIgnoreSource(nameof(ProviderAvailability.AvailabilityId))]
    [MapperIgnoreSource(nameof(ProviderAvailability.IsAvailable))]
    [MapperIgnoreSource(nameof(ProviderAvailability.IsDeleted))]
    [MapperIgnoreSource(nameof(ProviderAvailability.IsRecurring))]
    [MapperIgnoreSource(nameof(ProviderAvailability.ModifiedAt))]
    [MapperIgnoreSource(nameof(ProviderAvailability.StartTime))]
    [MapperIgnoreSource(nameof(ProviderAvailability.EndTime))]
    [MapperIgnoreSource(nameof(ProviderAvailability.TodaysEndTime))]
    [MapperIgnoreSource(nameof(ProviderAvailability.TodaysStartTime))]
    [MapperIgnoreSource(nameof(ProviderAvailability.WorkingDayMappings))]
    [MapProperty(nameof(ProviderAvailability.ProviderId), nameof(BookingRequest.ProviderId))]
    [MapProperty(nameof(ProviderAvailability.User.Name), nameof(BookingRequest.Name))]
    [MapperIgnoreTarget(nameof(BookingRequest.Description))]
    [MapperIgnoreTarget(nameof(BookingRequest.Duration))]
    [MapperIgnoreTarget(nameof(BookingRequest.Price))]
    [MapperIgnoreTarget(nameof(BookingRequest.Service))]
    public partial BookingRequest ProviderAvailabilityToBookingRequest(ProviderAvailability availability);

    public BookingRequest MapProviderAvailabilityToBookingRequest(ProviderAvailability availability)
    {
        BookingRequest bookingRequest = ProviderAvailabilityToBookingRequest(availability);
        bookingRequest.Service = availability.User.ProviderServiceMappings.FirstOrDefault(a => a.ProviderId == availability.ProviderId).Services.Name;
        bookingRequest.Description = availability.User.ProviderServiceMappings.FirstOrDefault(a => a.ProviderId == availability.ProviderId).Services.Description;
        bookingRequest.Price = availability.User.ProviderServiceMappings.FirstOrDefault(a => a.ProviderId == availability.ProviderId).Services.Price;
        bookingRequest.Duration = availability.User.ProviderServiceMappings.FirstOrDefault(a => a.ProviderId == availability.ProviderId).Services.Duration;
        return bookingRequest;
    }

    [MapProperty(nameof(Appointments.AppointmentDate), nameof(ShowMyBooking.Date))]
    [MapProperty(nameof(Appointments.AppointmentDate.Date), nameof(ShowMyBooking.Date))]
    [MapProperty(nameof(Appointments.Service.Duration), nameof(ShowMyBooking.Duration))]
    [MapProperty(nameof(Appointments.Service.Price), nameof(ShowMyBooking.Price))]
    [MapProperty(nameof(Appointments.Service.Name), nameof(ShowMyBooking.ServiceName))]
    [MapProperty(nameof(Appointments.Provider.Name), nameof(ShowMyBooking.ProviderName))]
    [MapProperty(nameof(Appointments.Provider.PhoneNo), nameof(ShowMyBooking.ProviderPhoneNo))]
    [MapperIgnoreSource(nameof(Appointments.CreatedAt))]
    [MapperIgnoreSource(nameof(Appointments.ModifiedAt))]
    [MapperIgnoreSource(nameof(Appointments.IsDeleted))]
    [MapperIgnoreSource(nameof(Appointments.Feedback))]
    [MapperIgnoreSource(nameof(Appointments.FeedbackId))]
    public partial ShowMyBooking MapAppointmentToShowMyBooking(Appointments appointment);

    [MapperIgnoreSource(nameof(ProviderBreak.Provider))]
    [MapProperty(nameof(ProviderBreak.Id), nameof(BreakViewModel.BreakId))]
    public partial BreakViewModel MapBreakToDTO(ProviderBreak providerBreak);

    [MapperIgnoreTarget(nameof(ProviderBreak.Provider))]
    [MapProperty(nameof(BreakViewModel.BreakId), nameof(ProviderBreak.Id))]
    public partial ProviderBreak MapDTOToBreak(BreakViewModel providerBreak);
}
