using System;
namespace DoctorService.DTOs
{
    public class DoctorResponse
    {
        public Guid Id { get; set; }
        public required string FullName { get; set; }
        public required string Specialization { get; set; }
        public required string Email { get; set; }
        public required string Phone { get; set; }
    }
}