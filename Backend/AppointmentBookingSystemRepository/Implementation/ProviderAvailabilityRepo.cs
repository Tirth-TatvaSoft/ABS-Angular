using AppointmentBookingSystemCore.Models;
using AppointmentBookingSystemRepository.Interface;
using Microsoft.EntityFrameworkCore;

namespace AppointmentBookingSystemRepository.Implementation;

public class ProviderAvailabilityRepo(AppointmentBookingSystemDbContext context) : IProviderAvailabilityRepo
{
    private readonly AppointmentBookingSystemDbContext _context = context;

    public async Task<ProviderAvailability> GetAvaibility(int providerId)
    {
        return await _context.ProviderAvailabilities.FirstOrDefaultAsync(avai => !avai.IsDeleted && avai.ProviderId == providerId);
    }


    public async Task ResetAllProviders()
    {
        List<ProviderAvailability> providers = await _context.ProviderAvailabilities.Where(provider => !provider.IsDeleted).ToListAsync();
        if (providers != null)
        {
            foreach (ProviderAvailability provider in providers)
            {
                provider.IsAvailable = false;
                provider.TodaysEndTime = null;
                provider.TodaysStartTime = null;
            }
        }
        await _context.SaveChangesAsync();
    }

    public async Task UpdateProviderAvaibility(ProviderAvailability availability)
    {
        _context.ProviderAvailabilities.Update(availability);
        await _context.SaveChangesAsync();
    }
}
