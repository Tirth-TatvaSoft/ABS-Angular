using AppointmentBookingSystemCore.Helper;
using AppointmentBookingSystemCore.Models;
using AppointmentBookingSystemCore.ViewModels;
using AppointmentBookingSystemRepository.Interface;
using AppointmentBookingSystemService.Interface;
using AppointmentBookingSystemService.Mappers;

namespace AppointmentBookingSystemService.Implementation;

public class CustomerService(ICustomerRepo custoemrRepo, BookingMapper bookingMapper, IProviderService providerService) : ICustomerService
{
    private readonly ICustomerRepo _customerRepo = custoemrRepo;
    private readonly IProviderService _providerService = providerService;
    private readonly BookingMapper _bookingMapper = bookingMapper;


    public async Task<(List<ShowMyBooking>, int)> GetBookingsByCustomerId(Pagination pagination, int userId)
    {
        List<ShowMyBooking> bookings = [];
        (List<Appointments> appointments, int count) = await _customerRepo.GetAppointmentsByCustomerId(pagination.PageNo, pagination.PageSize, pagination.Search, pagination.SortColumn, pagination.CurrOrder, userId);
        foreach (Appointments appointment in appointments)
        {
            bookings.Add(_bookingMapper.MapAppointmentToShowMyBooking(appointment));
        }
        return (bookings, count);
    }

    public async Task<(List<ShowMyBooking>, int)> GetBookingsByProviderId(Pagination pagination, int userId, string dateFilter)
    {
        List<ShowMyBooking> bookings = [];
        (List<Appointments> appointments, int count) = await _customerRepo.GetAppointmentsByProviderId(pagination.PageNo, pagination.PageSize, pagination.Search, pagination.SortColumn, pagination.CurrOrder, userId, dateFilter);
        foreach (Appointments appointment in appointments)
        {
            bookings.Add(_bookingMapper.MapAppointmentToShowMyBooking(appointment));
        }
        return (bookings, count);
    }
    
    public Pagination UpdatePageDetails(Pagination p)
    {
        p.MaxPage = (int)Math.Ceiling((double)p.Count / p.PageSize);
        p.Start = p.PageNo * p.PageSize + 1;
        p.End = (((p.PageNo * p.PageSize) + p.PageSize) >= p.Count) ? p.Count : (p.PageNo * p.PageSize) + p.PageSize;
        return p;
    }

}
