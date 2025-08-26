using AppointmentBookingSystemRepository.Interface;
using AppointmentBookingSystemService.Interface;

namespace AppointmentBookingSystemService.Implementation;

public class ProviderAvailabilityService(IProviderAvailabilityRepo providerAvailabilityRepo) : IProviderAvailabilityService
{
    private readonly IProviderAvailabilityRepo _providerAvailabilityRepo = providerAvailabilityRepo;


    public async Task ResetAllProviders()
    {
        await _providerAvailabilityRepo.ResetAllProviders();
    }
}
