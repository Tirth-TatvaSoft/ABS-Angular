using AppointmentBookingSystemCore.Models;
using AppointmentBookingSystemCore.ViewModels;
using Riok.Mapperly.Abstractions;
namespace AppointmentBookingSystemService.Mappers;

[Mapper]
public partial class AppointmentMapper
{
    [MapperIgnoreSource(nameof(Appointments.IsDeleted))]
    [MapperIgnoreSource(nameof(Appointments.CreatedAt))]
    [MapperIgnoreSource(nameof(Appointments.CustomerId))]
    [MapperIgnoreSource(nameof(Appointments.Customer))]
    [MapperIgnoreSource(nameof(Appointments.FeedbackId))]
    [MapperIgnoreSource(nameof(Appointments.Feedback))]
    [MapperIgnoreSource(nameof(Appointments.ModifiedAt))]
    [MapperIgnoreSource(nameof(Appointments.Provider))]
    [MapperIgnoreSource(nameof(Appointments.ProviderId))]
    [MapperIgnoreSource(nameof(Appointments.Service))]
    [MapperIgnoreSource(nameof(Appointments.Status))]
    [MapProperty(nameof(Appointments.AppointmentDate), nameof(BookingParameter.Date))]
    [MapProperty(nameof(Appointments.ServiceId), nameof(BookingParameter.Service))]
    public partial BookingParameter MapAppointmentToBookingParameter(Appointments appointment);

    [MapProperty(nameof(BookingRequestPayload.AppointmentService), nameof(Appointments.ServiceId))]
    [MapProperty(nameof(BookingRequestPayload.AppointmentProvider), nameof(Appointments.ProviderId))]
    [MapProperty(nameof(BookingRequestPayload.AppointmentTime), nameof(Appointments.StartTime))]
    [MapValue(nameof(Appointments.Status), "Pending")]
    [MapValue(nameof(Appointments.IsDeleted), false)]
    [MapperIgnoreTarget(nameof(Appointments.EndTime))]
    [MapperIgnoreTarget(nameof(Appointments.AppointmentId))]
    [MapperIgnoreTarget(nameof(Appointments.Customer))]
    [MapperIgnoreTarget(nameof(Appointments.Feedback))]
    [MapperIgnoreTarget(nameof(Appointments.Service))]
    [MapperIgnoreTarget(nameof(Appointments.FeedbackId))]
    [MapperIgnoreTarget(nameof(Appointments.Provider))]
    [MapperIgnoreTarget(nameof(Appointments.CreatedAt))]
    [MapperIgnoreTarget(nameof(Appointments.ModifiedAt))]
    public partial Appointments BookingParameterToAppointment(BookingRequestPayload appointment);

    public Appointments MapBookingParameterToAppointment(BookingRequestPayload bookingRequestPayload, TimeSpan duration)
    {
        Appointments appointment = BookingParameterToAppointment(bookingRequestPayload);
        appointment.EndTime = appointment.StartTime.Add(duration);
        appointment.CreatedAt = DateTime.UtcNow;
        appointment.ModifiedAt = DateTime.UtcNow;
        return appointment;
    }
}
