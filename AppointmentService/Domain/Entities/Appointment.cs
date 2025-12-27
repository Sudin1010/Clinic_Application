using AppointmentService.Domain.Enum;

namespace AppointmentService.Domain.Entities
{
    public class Appointment
    {
        public Guid Id { get; set; }
       public Guid PatientId { get; set; }
        public Guid DoctorId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Description { get; set; } = string.Empty;
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;
        public DateTime CreatedAt { get; set; }= DateTime.UtcNow;
        public DateTime ScheduledAt { get; set; } = DateTime.UtcNow;
        public  Appointment() { }
        public Appointment(Guid patientId, Guid doctorId, DateTime appointmentDate, DateTime scheduledAt, string description)
        {
            Id = Guid.NewGuid();
            PatientId = patientId;
            DoctorId = doctorId;
            AppointmentDate = setAppointMent(appointmentDate);
            Description = description;
            ScheduledAt = scheduledAt;
        }
        private DateTime setAppointMent(DateTime appointmentDate)
        {
            if (appointmentDate < DateTime.UtcNow)
            {
                throw new ArgumentException("Appointment date must be in the future.");
            }
            return appointmentDate;
        }
    }
}