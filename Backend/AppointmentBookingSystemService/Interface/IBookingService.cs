using AppointmentBookingSystemCore.ViewModels;

namespace AppointmentBookingSystemService.Interface;

public interface IBookingService
{
    public Task<bool> BookAppointment(BookingRequestPayload payload);
    public Task<int> CancelAppointment(int appointmentId);
    public Task<(int, int)> CompleteAppointment(int appointmentId);
    public Task<BookingParameter> GetAppointment(int appointmentId);
    public Task<List<BookingRequest>> GetServiceProviders(BookingParameter bookingParameter);
    public Task<List<ServiceSlotRequest>> GetServiceProviderSlots(BookingParameter bookingParameter, int providerId);
    public Task<int> RescheduleAppointment(BookingParameter bookingParameter, int appointmentProvider, int userId);
    public Task SetFeedback(FeedbackRequest feedback);
}
