using AutoMapper;
using AppointmentService.Domain.Entities;
using AppointmentService.DTOs;
using AppointmentService.Domain.Enum;

namespace AppointmentService.Mappings
{
    public class AppointmentMappingProfile : Profile
    {
        public AppointmentMappingProfile()
        {
            // Create
            CreateMap<CreateAppointmentDto, Appointment>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.Ignore());

            // Reschedule (not direct mapping for ScheduledAt)
            CreateMap<RescheduleAppointmentDto, Appointment>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.AppointmentId))
                .ForMember(dest => dest.ScheduledAt, opt => opt.MapFrom(src => src.NewScheduledAt)

               );

            // Domain → Response
            CreateMap<Appointment, AppointmentResponseDto>()
                .ForMember(dest => dest.Status, opt =>
                    opt.MapFrom(src => src.Status.ToString()));
        }
    }
}
