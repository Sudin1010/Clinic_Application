using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AppointmentService.Domain.Entities;

namespace AppointmentService.Interfaces
{
    public interface IAppointmentRepository
    {
        Task<IEnumerable<Appointment>> GetAllAsync();
        Task<Appointment?> GetByIdAsync(Guid id);
        Task<IEnumerable<Appointment>> GetByDoctorIdAsync(Guid doctorId);

        Task AddAsync(Appointment appointment);
        void Update(Appointment appointment);
        void Remove(Appointment appointment);
    }
}
