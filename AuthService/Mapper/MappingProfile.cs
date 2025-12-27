using AutoMapper;
using AuthService.Domain.Entities;
using AuthService.DTOs;

namespace AuthService.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Map User to LoginResponseDto
            CreateMap<User, LoginResponseDto>()
                .ForMember(dest => dest.Password, opt => opt.Ignore()) // Don't return password
                .ForMember(dest => dest.AccessToken, opt => opt.Ignore()) // Set manually
                .ForMember(dest => dest.RefreshToken, opt => opt.Ignore()); // Set manually
            
            // If we were to map RegisterDto to User, we would need to handle the constructor
            // But since User requires Hash/Salt which are generated, we might skip this or use a custom constructor
            // For now, we'll keep it strict for the response mapping.
        }
    }
}
