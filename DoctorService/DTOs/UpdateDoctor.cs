using System;
using System.ComponentModel.DataAnnotations;
namespace DoctorService.DTOs
{
    public class UpdateDoctor
    {
        [Required]
        public Guid Id { get; set; }
        [Required]
        [MaxLength(200)]
        public required string FullName { get; set; }
        [Required]
        [MaxLength(100)]
        public required string Specialization { get; set; }
        [Required]
        [EmailAddress]
        [MaxLength(200)]
        public required string Email { get; set; }
        [Required]
        [Phone]
        public required string Phone { get; set; }
    }
}