using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AppointmentService.DTOs;

namespace AppointmentService.Interfaces
{
    public interface IAppointmentService
    {
        Task<AppointmentResponseDto> CreateAppointmentAsync(CreateAppointmentDto dto);
        Task<AppointmentResponseDto> RescheduleAppointmentAsync(RescheduleAppointmentDto dto);
        Task CancelAppointmentAsync(CancelAppointmentDto dto);
        Task MarkAppointmentCompletedAsync(CompleteAppointmentDto dto);

        Task<IEnumerable<AppointmentResponseDto>> GetDoctorAppointmentsAsync(DoctorAppointmentsQueryDto dto);

        // Admin
        Task<IEnumerable<AppointmentResponseDto>> GetAllAppointmentsAsync();
    }
}
