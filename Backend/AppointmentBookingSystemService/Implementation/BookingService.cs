using AppointmentBookingSystemCore.Models;
using AppointmentBookingSystemCore.ViewModels;
using AppointmentBookingSystemRepository.Interface;
using AppointmentBookingSystemService.Interface;
using AppointmentBookingSystemService.Mappers;
using Hangfire;
using Microsoft.Extensions.Configuration;

namespace AppointmentBookingSystemService.Implementation;

public class BookingService(IBookingRepo bookingRepo, ICustomerRepo customerRepo, IMailService mailService, ILoginService loginService, IServiceRepo serviceRepo, AppointmentMapper appointmentMapper, BookingMapper bookingMapper, FeedbackMapper feedbackMapper, IConfiguration config) : IBookingService
{
    private readonly IBookingRepo _bookingRepo = bookingRepo;
    private readonly ICustomerRepo _customerRepo = customerRepo;
    private readonly IServiceRepo _serviceRepo = serviceRepo;
    private readonly ILoginService _loginService = loginService;
    private readonly IMailService _mailService = mailService;
    private readonly IConfiguration _config = config;
    private readonly AppointmentMapper _AppointmentMapper = appointmentMapper;
    private readonly BookingMapper _bookingMapper = bookingMapper;
    private readonly FeedbackMapper _feedbackMapper = feedbackMapper;

    #region Reschedule Cancel Complete Appointment


    public async Task<BookingParameter> GetAppointment(int appointmentId)
    {
        Appointments appointment = await _bookingRepo.GetAppointmentById(appointmentId);
        BookingParameter bookingParameter = _AppointmentMapper.MapAppointmentToBookingParameter(appointment);
        return bookingParameter;
    }

    public async Task<int> CancelAppointment(int appointmentId)
    {
        Appointments appointment = await _bookingRepo.GetAppointmentById(appointmentId);
        if (appointment != null)
        {
            appointment.Status = "Cancelled";
            appointment.ModifiedAt = DateTime.UtcNow;
            await _bookingRepo.RescheduleAppointment(appointment);

            Service service = await _serviceRepo.GetServiceById(appointment.ServiceId);
            ProfileDTO customer = await _loginService.GetUserDetails(appointment.CustomerId);
            ProfileDTO provider = await _loginService.GetUserDetails(appointment.ProviderId);
            DateTime appointmentDateTime = appointment.AppointmentDate.Date.Add(appointment.StartTime.ToTimeSpan());
            DateTime startTimeUtc = appointmentDateTime;

            await _mailService.SendCancelEmail(customer.Email, customer.Name, provider.Name, provider.PhoneNo, service.Name, startTimeUtc);
            await _mailService.SendCancelEmail(provider.Email, provider.Name, customer.Name, customer.PhoneNo, service.Name, startTimeUtc);

            return appointment.ProviderId;
        }
        return 0;
    }

    public async Task<(int, int)> CompleteAppointment(int appointmentId)
    {
        Appointments appointment = await _bookingRepo.GetAppointmentById(appointmentId);
        if (appointment != null)
        {
            appointment.Status = "Completed";
            appointment.ModifiedAt = DateTime.UtcNow;
            await _bookingRepo.RescheduleAppointment(appointment);

            Service service = await _serviceRepo.GetServiceById(appointment.ServiceId);
            ProfileDTO customer = await _loginService.GetUserDetails(appointment.CustomerId);
            ProfileDTO provider = await _loginService.GetUserDetails(appointment.ProviderId);
            DateTime appointmentDateTime = appointment.AppointmentDate.Date.Add(appointment.StartTime.ToTimeSpan());
            DateTime startTimeUtc = appointmentDateTime;

            // feedback link by mail        

            await _mailService.SendFeedbackEmail(customer.Email, customer.Name, provider.Name, provider.PhoneNo, service.Name, startTimeUtc, appointmentId);
            return (appointment.CustomerId, appointment.ProviderId);
        }
        return (0, 0);
    }

    public async Task<int> RescheduleAppointment(BookingParameter bookingParameter, int appointmentProvider, int userId)
    {
        Service service = await _serviceRepo.GetServiceById(bookingParameter.Service);

        Appointments appointment = await _bookingRepo.GetAppointmentById(bookingParameter.AppointmentId);
        int previousProvider = appointment.ProviderId;
        appointment.AppointmentDate = (DateTime)bookingParameter.Date;
        appointment.ModifiedAt = DateTime.UtcNow;
        appointment.ServiceId = bookingParameter.Service;
        appointment.ProviderId = appointmentProvider;
        appointment.StartTime = (TimeOnly)bookingParameter.StartTime;
        appointment.EndTime = bookingParameter.StartTime.Value.Add(service.Duration);

        await _bookingRepo.RescheduleAppointment(appointment);

        ProfileDTO customer = await _loginService.GetUserDetails(appointment.CustomerId);
        ProfileDTO provider = await _loginService.GetUserDetails(appointmentProvider);
        DateTime appointmentDateTime = bookingParameter.Date.Value.Date.Add(bookingParameter.StartTime.Value.ToTimeSpan());
        DateTime startTimeUtc = appointmentDateTime;
        DateTime oneHourBefore = startTimeUtc.AddHours(-1);
        DateTime oneDayBefore = startTimeUtc.AddDays(-1);

        await _mailService.SendRescheduleEmail(customer.Email, customer.Name, provider.Name, provider.PhoneNo, service.Name, startTimeUtc);
        await _mailService.SendRescheduleEmail(provider.Email, provider.Name, customer.Name, customer.PhoneNo, service.Name, startTimeUtc);

        BackgroundJob.Schedule(() => _mailService.SendRescheduleEmail(customer.Email, customer.Name, provider.Name, provider.PhoneNo, service.Name, startTimeUtc), oneDayBefore);
        BackgroundJob.Schedule(() => _mailService.SendRescheduleEmail(customer.Email, customer.Name, provider.Name, provider.PhoneNo, service.Name, startTimeUtc), oneHourBefore);

        return previousProvider;
    }

    #endregion

    #region Book Appointment
    public async Task<bool> BookAppointment(BookingRequestPayload booking)
    {
        Appointments isActiveApppoint = await _bookingRepo.IsActiveApppoint(booking.CustomerId, booking.AppointmentTime, booking.AppointmentDate);
        if (isActiveApppoint != null)
        {
            return false;
        }
        Service service = await _serviceRepo.GetServiceById(booking.AppointmentService);

        Appointments appointment = _AppointmentMapper.MapBookingParameterToAppointment(booking, service.Duration);

        await _bookingRepo.BookAppointment(appointment);
        ProfileDTO customer = await _loginService.GetUserDetails(booking.CustomerId);
        ProfileDTO provider = await _loginService.GetUserDetails(booking.AppointmentProvider);
        DateTime appointmentDateTime = booking.AppointmentDate.Date.Add(booking.AppointmentTime.ToTimeSpan());
        DateTime startTimeUtc = appointmentDateTime;
        DateTime oneHourBefore = startTimeUtc.AddHours(-1);
        DateTime oneDayBefore = startTimeUtc.AddDays(-1);

        await _mailService.SendBookingEmail(customer.Email, customer.Name, provider.Name, provider.PhoneNo, service.Name, startTimeUtc);
        BackgroundJob.Schedule(() => _mailService.SendReminderEmail(customer.Email, customer.Name, provider.Name, provider.PhoneNo, service.Name, startTimeUtc), oneDayBefore);
        BackgroundJob.Schedule(() => _mailService.SendReminderEmail(customer.Email, customer.Name, provider.Name, provider.PhoneNo, service.Name, startTimeUtc), oneHourBefore);

        return true;
    }

    public async Task<List<BookingRequest>> GetServiceProviders(BookingParameter bookingParameter)
    {
        List<ProviderAvailability> availabilities = await _bookingRepo.getAvailableProviders((DateTime)bookingParameter.Date, (TimeOnly)bookingParameter.EndTime, (TimeOnly)bookingParameter.StartTime, bookingParameter.Service);


        List<BookingRequest> availableProviders = new();
        foreach (ProviderAvailability availability in availabilities)
        {
            availableProviders.Add(_bookingMapper.MapProviderAvailabilityToBookingRequest(availability));
        }
        return availableProviders;
    }

    public async Task<List<ServiceSlotRequest>> GetServiceProviderSlots(BookingParameter bookingParameter, int providerId)
    {
        Service service = await _serviceRepo.GetServiceById(bookingParameter.Service);
        ProviderAvailability providerAvailability = await _bookingRepo.GetProviderAvaibility(providerId);

        bool isToday = DateOnly.FromDateTime((DateTime)bookingParameter.Date) == DateOnly.FromDateTime(DateTime.Today);
        TimeOnly todaysEndTime = isToday ? providerAvailability.TodaysEndTime ?? providerAvailability.EndTime : providerAvailability.EndTime;
        TimeOnly todaysStartTime = isToday ? providerAvailability.TodaysStartTime ?? providerAvailability.StartTime : providerAvailability.StartTime;
        TimeOnly latestStartTime = (bookingParameter.EndTime < providerAvailability.EndTime) ? bookingParameter.EndTime.Value.AddMinutes(-service.Duration.TotalMinutes) : providerAvailability.EndTime.AddMinutes(-service.Duration.TotalMinutes);

        if (latestStartTime < bookingParameter.StartTime)
        {
            return null;
        }

        List<ServiceSlotRequest> slots = [];

        List<Appointments> appointments = await _bookingRepo.GetSlots((DateTime)bookingParameter.Date, providerId);
        List<ProviderBreak> breaks = [];
        if (isToday)
        {
            breaks = await _customerRepo.GetBreaksByProviderId(providerId);
        }
        for (TimeOnly slotStart = bookingParameter.StartTime.Value; slotStart <= latestStartTime; slotStart = slotStart.AddMinutes(service.Duration.TotalMinutes))
        {
            TimeOnly slotEnd = slotStart.AddMinutes(service.Duration.TotalMinutes);
            bool isConflictingAppointment = appointments.Any(ap =>
                !(slotEnd <= ap.StartTime || slotStart >= ap.EndTime)
            );
            bool isConflictingBreak = breaks.Any(b =>
                !(slotEnd <= b.StartTime || slotStart >= b.EndTime)
            );
            if (isConflictingAppointment)
            {
                Appointments conflictingAppointment = appointments.First(ap =>
                    !(slotEnd <= ap.StartTime || slotStart >= ap.EndTime));
                slotStart = conflictingAppointment.EndTime.AddMinutes(-service.Duration.TotalMinutes);
            }
            else if (isConflictingBreak)
            {
                ProviderBreak confilictBreak = breaks.First(cb =>
                !(slotEnd <= cb.StartTime || slotStart >= cb.EndTime));
                slotStart = confilictBreak.EndTime.AddMinutes(-service.Duration.TotalMinutes);

            }
            if (!(isConflictingAppointment || isConflictingBreak))
            {
                ServiceSlotRequest slot = new()
                {
                    StartTime = slotStart,
                    EndTime = slotEnd
                };
                slots.Add(slot);
            }
        }
        return slots;
    }

    #endregion

    #region Feedback
    public async Task SetFeedback(FeedbackRequest request)
    {
        Feedback feedback = _feedbackMapper.MapFeedbackREquestToFeedback(request);
        int feedbackId = await _bookingRepo.SetFeedback(feedback);
        await _bookingRepo.AttachFeedbackAppointment(feedbackId, request.AppointmentId);
    }

    #endregion

}
