using AppointmentBookingSystemCore.Models;
namespace AppointmentBookingSystemRepository.Interface;

public interface ITodaysScheduleRepo
{
    public Task<int> AddTodaysBreak(ProviderBreak providerBreak1);
    public Task DeleteTodaysBreak(int breakId);
    public Task<ProviderBreak> GetProviderBreak(int breakId);
    public Task ResetAllBreaks();

    public Task UpdateTodaysBreak(ProviderBreak providerBreak);
}
