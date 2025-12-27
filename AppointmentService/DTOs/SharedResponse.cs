using AppointmentService.Domain.Enum;
using System;

namespace AppointmentService.DTOs
{
    public class AppointmentResponseDto
    {
        public Guid Id { get; set; }
        public Guid DoctorId { get; set; }
        public Guid PatientId { get; set; }
        public DateTime ScheduledAt { get; set; }
        public AppointmentStatus Status { get; set; } 
    }
}
