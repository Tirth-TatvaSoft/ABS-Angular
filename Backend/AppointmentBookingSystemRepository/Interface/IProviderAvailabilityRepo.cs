
using AppointmentBookingSystemCore.Models;

namespace AppointmentBookingSystemRepository.Interface;

public interface IProviderAvailabilityRepo
{
    public Task<ProviderAvailability> GetAvaibility(int userId);

    public Task ResetAllProviders();
    public Task UpdateProviderAvaibility(ProviderAvailability availability);
}
