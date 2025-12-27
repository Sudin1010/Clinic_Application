using DoctorService.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DoctorService.Services.Interfaces
{
    public interface IDoctorService
    {
        Task<DoctorResponse> CreateDoctorAsync(CreateDoctor createDoctor);
        Task<DoctorResponse?> GetDoctorByIdAsync(Guid id);
        Task<IEnumerable<DoctorResponse>> GetAllDoctorsAsync();
        Task<DoctorResponse> UpdateDoctorAsync(UpdateDoctor updateDoctor);
        Task<bool> DeleteDoctorAsync(Guid id);
    }
}
