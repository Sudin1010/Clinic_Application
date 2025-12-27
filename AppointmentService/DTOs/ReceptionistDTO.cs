using System;

namespace AppointmentService.DTOs
{
    public class CreateAppointmentDto
    {
        public Guid DoctorId { get; set; }
        public Guid PatientId { get; set; }
        public DateTime ScheduledAt { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime AppointmentDate { get;  set; }
    }

    public class RescheduleAppointmentDto
    {
        public Guid AppointmentId { get; set; }
        public DateTime NewScheduledAt { get; set; }
    }

    public class CancelAppointmentDto
    {
        public Guid AppointmentId { get; set; }
    }
}
