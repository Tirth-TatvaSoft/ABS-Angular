using AppointmentBookingSystemCore.Models;
using AppointmentBookingSystemCore.ViewModels;
using AppointmentBookingSystemRepository.Interface;
using Microsoft.EntityFrameworkCore;

namespace AppointmentBookingSystemRepository.Implementation;

public class BookingRepo : IBookingRepo
{
    private readonly AppointmentBookingSystemDbContext _context;
    public BookingRepo(AppointmentBookingSystemDbContext context)
    {
        _context = context;
    }

    public async Task AttachFeedbackAppointment(int feedbackId, int appointmentId)
    {
        Appointments appointment = await _context.Appointments.FirstOrDefaultAsync(app => app.AppointmentId == appointmentId);
        if (appointment != null)
        {
            appointment.FeedbackId = feedbackId;
        }
        await _context.SaveChangesAsync();
    }


    public async Task BookAppointment(Appointments appointment)
    {
        await _context.Appointments.AddAsync(appointment);
        await _context.SaveChangesAsync();
    }

    public async Task<Appointments> GetAppointmentById(int appointmentId)
    {
        return await _context.Appointments.FirstOrDefaultAsync(app => !app.IsDeleted && app.AppointmentId == appointmentId);
    }

    public async Task<List<ProviderAvailability>> getAvailableProviders(DateTime date, TimeOnly endTime, TimeOnly startTime, int service)
    {
        string weekday = date.ToString("dddd");
        bool isToday = DateOnly.FromDateTime(date) == DateOnly.FromDateTime(DateTime.Today);

        TimeSpan serviceDuration = await _context.Services
            .Where(s => s.ServiceId == service && !s.IsDeleted)
            .Select(s => s.Duration)
            .FirstOrDefaultAsync();

        TimeOnly latestPossibleStartTime = endTime.AddMinutes(-serviceDuration.TotalMinutes);

        List<ProviderAvailability> availabilities = await _context.ProviderAvailabilities
            .Include(pa => pa.User)
                .ThenInclude(p => p.ProviderServiceMappings.Where(spm => !spm.IsDeleted && spm.ServiceId == service))
                .ThenInclude(s => s.Services)
            .Include(pa => pa.User)
                .ThenInclude(p => p.ProviderBreaks)
            .Include(pa => pa.User.AppointmentProviders
                .Where(ap =>
                    !ap.IsDeleted &&
                    ap.AppointmentDate == date &&
                    (ap.Status == "Pending")
                ))
            .Include(pa => pa.WorkingDayMappings)
            .Where(pa =>
                !pa.IsDeleted &&
                (
                    (
                        isToday && pa.IsAvailable && (pa.TodaysStartTime ?? pa.StartTime) <= startTime
                    ) ||
                    (
                        !isToday && pa.IsRecurring &&
                        pa.WorkingDayMappings.Any(wdm => !wdm.IsDeleted && wdm.WeekDay == weekday) && pa.StartTime <= startTime
                    )
                )
            ).ToListAsync();

        List<ProviderAvailability> result = [];

        foreach (ProviderAvailability pa in availabilities)
        {
            if (pa.User == null ||
                !pa.User.ProviderServiceMappings.Any(spm => spm.ServiceId == service))
                continue;

            TimeOnly todaysEndTime = isToday ? pa.TodaysEndTime ?? pa.EndTime : pa.EndTime;
            TimeOnly todaysStartTime = isToday ? pa.TodaysStartTime ?? pa.StartTime : pa.StartTime;
            bool hasValidSlot = false;
            latestPossibleStartTime = (todaysEndTime < endTime) ? todaysEndTime.AddMinutes(-serviceDuration.TotalMinutes) : endTime.AddMinutes(-serviceDuration.TotalMinutes);
            for (TimeOnly slotStart = startTime; slotStart <= latestPossibleStartTime; slotStart = slotStart.AddMinutes(1))
            {
                TimeOnly slotEnd = slotStart.Add(serviceDuration);

                bool isConflictingAppointment = pa.User.AppointmentProviders.Any(ap =>
                    !(slotEnd <= ap.StartTime || slotStart >= ap.EndTime)
                );

                bool isConflictingBreak = pa.User.ProviderBreaks.Any(pb =>
                    !(slotEnd <= pb.StartTime || slotStart >= pb.EndTime)
                );

                if (!(isConflictingAppointment || isConflictingBreak))
                {
                    hasValidSlot = true;
                    break;
                }
            }
            if (hasValidSlot) result.Add(pa);
        }

        return result.Distinct().ToList();

    }

    public async Task<List<Appointments>> GetSlots(DateTime date, int providerId)
    {
        List<Appointments> appointments = await _context.Appointments
        .Where(app => !app.IsDeleted &&
         app.AppointmentDate.Date == date.Date &&
         app.ProviderId == providerId &&
         (app.Status == "Pending")).ToListAsync();

        return appointments;
    }

    public async Task<ProviderAvailability> GetProviderAvaibility(int providerId)
    {
        return await _context.ProviderAvailabilities.FirstOrDefaultAsync(pa => pa.ProviderId == providerId);
    }

    public async Task RescheduleAppointment(Appointments reschedule)
    {
        _context.Appointments.Update(reschedule);
        await _context.SaveChangesAsync();
    }

    public async Task<int> SetFeedback(Feedback feedback)
    {
        await _context.Feedbacks.AddAsync(feedback);
        await _context.SaveChangesAsync();
        return feedback.FeedbackId;
    }

    public async Task<bool> TodaysAppointments(int userId)
    {
        List<Appointments> todaysAppointments = await _context.Appointments.Where(app => !app.IsDeleted && app.ProviderId == userId && app.AppointmentDate == DateTime.Now.Date && app.Status == "Pending").ToListAsync();
        return todaysAppointments.Count == 0;
    }

    public async Task<Appointments> IsActiveApppoint(int customerId, TimeOnly appointmentTime, DateTime appointmentDate)
    {
        return await _context.Appointments.FirstOrDefaultAsync(app => !app.IsDeleted &&
            app.AppointmentDate == appointmentDate.Date &&
            (appointmentTime >= app.StartTime && appointmentTime <= app.EndTime) &&
            app.CustomerId == customerId &&
            app.Status == "Pending"
        );
    }
}
