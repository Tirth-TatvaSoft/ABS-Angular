using AppointmentBookingSystemCore.Models;
using AppointmentBookingSystemCore.ViewModels;
using AppointmentBookingSystemRepository.Interface;
using AppointmentBookingSystemService.Interface;
using AppointmentBookingSystemService.Mappers;

namespace AppointmentBookingSystemService.Implementation;

public class TodaysScheduleService(ITodaysScheduleRepo todaysScheduleRepo, ICustomerRepo custoemrRepo, IProviderAvailabilityRepo providerAvailabilityRepo, BookingMapper bookingMapper, IProviderService providerService, ICustomerService customerService) : ITodaysScheduleService
{
    private readonly ITodaysScheduleRepo _todaysScheduleRepo = todaysScheduleRepo;
    private readonly ICustomerRepo _customerRepo = custoemrRepo;
    private readonly IProviderAvailabilityRepo _providerAvailabilityRepo = providerAvailabilityRepo;
    private readonly IProviderService _providerService = providerService;
    private readonly ICustomerService _customerService = customerService;
    private readonly BookingMapper _bookingMapper = bookingMapper;

    public async Task<TodaysScheduleViewModel> GetTodaysSchedule(int providerId)
    {
        ProviderAvailability availability = await _providerAvailabilityRepo.GetAvaibility(providerId);
        TodaysScheduleViewModel schedule = new()
        {
            Breaks = await GetProvidersTodaysBreaks(providerId),
        };
        schedule.StartTime = availability.TodaysStartTime ?? availability.StartTime;
        schedule.EndTime = availability.TodaysEndTime ?? availability.EndTime;
        (schedule.Appointments, _) = await _customerService.GetBookingsByProviderId(new() { PageSize = 0 }, providerId, "Today");
        return schedule;
    }

    public async Task<int> SetTodaysBreak(BreakViewModel request)
    {
        if (request.BreakId == 0)
        {
            ProviderBreak providerBreak1 = _bookingMapper.MapDTOToBreak(request);
            int breakId = await _todaysScheduleRepo.AddTodaysBreak(providerBreak1);
            return breakId;
        }
        ProviderBreak providerBreak = await _todaysScheduleRepo.GetProviderBreak(request.BreakId);
        providerBreak.EndTime = request.EndTime;
        providerBreak.StartTime = request.StartTime;
        await _todaysScheduleRepo.UpdateTodaysBreak(providerBreak);
        return request.BreakId;
    }

    public async Task<bool> DeleteTodaysBreak(int breakId)
    {
        await _todaysScheduleRepo.DeleteTodaysBreak(breakId);
        return true;
    }

    public async Task<bool> SetTodaysSchedule(int providerId, TodaysScheduleRequest scheduleRequest)
    {
        if (!scheduleRequest.EnableTimeEdit) return false;
        ProviderAvailability availability = await _providerAvailabilityRepo.GetAvaibility(providerId);
        bool isvalid = await ValidateScheduleRequest(scheduleRequest, providerId);
        if (isvalid)
        {
            availability.TodaysStartTime = scheduleRequest.StartTime;
            availability.TodaysEndTime = scheduleRequest.EndTime;
            availability.ModifiedAt = DateTime.UtcNow;
            await _providerAvailabilityRepo.UpdateProviderAvaibility(availability);
            return true;
        }
        return false;
    }

    private async Task<List<BreakViewModel>> GetProvidersTodaysBreaks(int providerId)
    {
        List<BreakViewModel> breaks = [];
        List<ProviderBreak> breaksList = await _customerRepo.GetBreaksByProviderId(providerId);
        foreach (ProviderBreak providerBreak in breaksList)
        {
            breaks.Add(_bookingMapper.MapBreakToDTO(providerBreak));
        }
        return breaks;
    }

    private async Task<bool> ValidateScheduleRequest(TodaysScheduleRequest request, int providerId)
    {
        if (request.Date == DateOnly.FromDateTime(DateTime.Now))
        {
            (List<ShowMyBooking> appointments, _) = await _customerService.GetBookingsByProviderId(new() { PageSize = 0 }, providerId, "Today");
            if (appointments == null || appointments.Count == 0)
            {
                // No appointments today — allow any valid time range
                return request.StartTime < request.EndTime;
            }
            var earliestStart = appointments.Min(a => a.StartTime);
            var latestEnd = appointments.Max(a => a.EndTime);

            bool isStartValid = request.StartTime <= earliestStart;
            bool isEndValid = request.EndTime >= latestEnd;
            bool isRangeValid = request.StartTime < request.EndTime;

            return isStartValid && isEndValid && isRangeValid;
        }
        return false;
    }

    public async Task ResetAllBreaks()
    {
        await _todaysScheduleRepo.ResetAllBreaks();
    }
}
