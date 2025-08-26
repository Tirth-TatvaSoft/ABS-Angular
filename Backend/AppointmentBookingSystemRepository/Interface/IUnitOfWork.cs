using AppointmentBookingSystemCore.Interface;
using AppointmentBookingSystemCore.Models;

namespace AppointmentBookingSystemRepository.Interface;

public interface IUnitOfWork
{
    IRepository<Service> Service { get; }
    Task<int> CompleteAsync();
}
