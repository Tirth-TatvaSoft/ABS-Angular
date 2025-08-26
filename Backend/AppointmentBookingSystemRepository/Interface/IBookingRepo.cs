using AppointmentBookingSystemCore.Models;

namespace AppointmentBookingSystemRepository.Interface;

public interface IBookingRepo
{
    public Task AttachFeedbackAppointment(int feedbackId, int appointmentId);

    public Task BookAppointment(Appointments appointment);
    public Task<Appointments> GetAppointmentById(int appointmentId);
    public Task<List<ProviderAvailability>> getAvailableProviders(DateTime date, TimeOnly endTime, TimeOnly startTime, int service);
    public Task<ProviderAvailability> GetProviderAvaibility(int providerId);

    public Task<List<Appointments>> GetSlots(DateTime date, int providerId);
    public Task<Appointments> IsActiveApppoint(int customerId, TimeOnly appointmentTime, DateTime appointmentDate);

    public Task RescheduleAppointment(Appointments reschedule);
    public Task<int> SetFeedback(Feedback feedback);
    public Task<bool> TodaysAppointments(int userId);

}
