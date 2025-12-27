using AutoMapper;
using DoctorService.Domain.Entities;
using DoctorService.DTOs;

namespace DoctorService.Mappings
{
    public class DoctorProfile : Profile
    {
        public DoctorProfile()
        {
            CreateMap<Doctor, DoctorResponse>()
                .ReverseMap();

            CreateMap<CreateDoctor, Doctor>()
                .ConstructUsing(src =>
                    new Doctor(
                        src.FullName,
                        src.Specialization,
                        src.Email,
                        src.Phone
                    )
                );

        }
    }
}
