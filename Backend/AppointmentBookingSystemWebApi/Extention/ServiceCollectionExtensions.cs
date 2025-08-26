using AppointmentBookingSystemCore.Interface;
using AppointmentBookingSystemRepository.Implementation;
using AppointmentBookingSystemRepository.Interface;
using AppointmentBookingSystemService.Implementation;
using AppointmentBookingSystemService.Interface;
using AppointmentBookingSystemService.mappers;
using AppointmentBookingSystemService.Mappers;

namespace AppointmentBookingSystemWeb.Extentions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddProjectServices(this IServiceCollection services)
    {
        services.AddScoped<ILoginService, LoginService>();
        services.AddScoped<ILoginRepo, LoginRepo>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IMailService, MailService>();
        services.AddScoped<ISessionService, SessionService>();
        services.AddScoped<IServiceService, ServiceService>();
        services.AddScoped<IServiceRepo, ServiceRepo>();
        services.AddScoped<IProviderService, ProviderService>();
        services.AddScoped<IProviderRepo, ProviderRepo>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<IBookingRepo, BookingRepo>();
        services.AddScoped<ITodaysScheduleService, TodaysScheduleService>();
        services.AddScoped<ITodaysScheduleRepo, TodaysScheduleRepo>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<ICustomerRepo, CustomerRepo>();
        services.AddScoped<IProviderAvailabilityService, ProviderAvailabilityService>();
        services.AddScoped<IProviderAvailabilityRepo, ProviderAvailabilityRepo>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IDashboardRepo, DashboardRepo>();
        services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddSingleton<ProviderMapper>();
        services.AddSingleton<AppointmentMapper>();
        services.AddSingleton<BookingMapper>();
        services.AddSingleton<FeedbackMapper>();
        services.AddSingleton<ServiceMapper>();
        services.AddSingleton<LoginMapper>();
        return services;
    }
}
