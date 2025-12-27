using System;

namespace AppointmentService.DTOs
{
    public class DoctorAppointmentsQueryDto
    {
        public Guid DoctorId { get; set; }
    }

    public class CompleteAppointmentDto
    {
        public Guid AppointmentId { get; set; }
    }
}
