using AppointmentBookingSystemCore.ViewModels;

namespace AppointmentBookingSystemService.Interface;

public interface ITodaysScheduleService
{
    public Task<TodaysScheduleViewModel> GetTodaysSchedule(int providerId);
    public Task<int> SetTodaysBreak(BreakViewModel providerBreak);
    public Task<bool> DeleteTodaysBreak(int breakId);
    public Task ResetAllBreaks();
    public Task<bool> SetTodaysSchedule(int providerId, TodaysScheduleRequest scheduleRequest);
}
