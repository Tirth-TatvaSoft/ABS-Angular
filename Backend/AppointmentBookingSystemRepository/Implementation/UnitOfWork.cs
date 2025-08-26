using System.Threading.Tasks;
using AppointmentBookingSystemCore.Interface;
using AppointmentBookingSystemCore.Models;
using AppointmentBookingSystemRepository.Interface;

namespace AppointmentBookingSystemRepository.Implementation;

public class UnitOfWork : IUnitOfWork
{
    public IRepository<Service> Service { get; private set; }
    private readonly AppointmentBookingSystemDbContext _context;
    public UnitOfWork(AppointmentBookingSystemDbContext context)
    {
        _context = context;
        Service = new GenericRepository<Service>(_context);
    }
    public async Task<int> CompleteAsync()
    {
        return await _context.SaveChangesAsync();
    }
    public async Task Dispose()
    {
        await _context.DisposeAsync();
    }

}
