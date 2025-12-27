using DoctorService.Domain.Entities;

namespace DoctorService.Repository.Interface
{
    public interface IDoctorRepository
    {
        Task<Doctor?> GetByIdAsync(Guid id);
        Task<List<Doctor>> GetAllAsync();
        Task AddAsync(Doctor doctor);
        void Update(Doctor doctor);
        void Delete(Doctor doctor);
    }
}
