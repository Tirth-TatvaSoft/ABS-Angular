using AppointmentBookingSystemCore.Models;
using AppointmentBookingSystemCore.ViewModels;
using AppointmentBookingSystemRepository.Interface;
using Microsoft.EntityFrameworkCore;

namespace AppointmentBookingSystemRepository.Implementation;

public class TodaysScheduleRepo(AppointmentBookingSystemDbContext context) : ITodaysScheduleRepo
{
    private readonly AppointmentBookingSystemDbContext _context = context;

    public async Task<int> AddTodaysBreak(ProviderBreak providerBreak)
    {
        await _context.AddAsync(providerBreak);
        await _context.SaveChangesAsync();
        return providerBreak.Id;
    }

    public async Task DeleteTodaysBreak(int breakId)
    {
        await _context.ProviderBreaks.Where(b => b.Id == breakId).ExecuteDeleteAsync();
        // await _context.SaveChangesAsync();
    }


    public async Task<ProviderBreak> GetProviderBreak(int breakId)
    {
        return await _context.ProviderBreaks.FirstOrDefaultAsync(b => b.Id == breakId);
    }

    public async Task ResetAllBreaks()
    {
        await _context.ProviderBreaks.ExecuteDeleteAsync();
    }


    public async Task UpdateTodaysBreak(ProviderBreak providerBreak)
    {
        _context.Update(providerBreak);
        await _context.SaveChangesAsync();
    }
}
