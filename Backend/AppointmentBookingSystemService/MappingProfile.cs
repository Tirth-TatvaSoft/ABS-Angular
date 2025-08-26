using AppointmentBookingSystemCore.Models;
using AppointmentBookingSystemCore.ViewModels;
using AutoMapper;

namespace AppointmentBookingSystemService;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Users, RegisterRequest>()
        .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.Name));
        CreateMap<RegisterRequest, Users>()
             .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.FullName));

        CreateMap<Service, ServiceDTO>()
        .ForMember(dest => dest.Duration, opt => opt.MapFrom(src => src.Duration.TotalMinutes));
        CreateMap<ServiceDTO, Service>();

        CreateMap<Users, ProviderDTO>()
        .ForMember(dest => dest.ProviderId, opt => opt.MapFrom(src => src.UserId));
        CreateMap<ProviderDTO, Users>()
             .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.ProviderId));

        //    CreateMap<Appointments, BookingParameter>()
        //    .ForMember(dest => dest.Date, opt => opt.MapFrom(src => src.AppointmentDate))
        //    .ForMember(dest => dest.Service, opt => opt.MapFrom(src => src.ProviderId));
        //    CreateMap<BookingParameter, Appointments>()
        //         .ForMember(dest => dest.AppointmentDate, opt => opt.MapFrom(src => src.Date))
        //         .ForMember(dest => dest.ProviderId, opt => opt.MapFrom(src => src.Service));

    }
}
