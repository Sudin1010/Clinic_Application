using AppointmentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AppointmentService.Data
{
    public class AppointmentDbContext : DbContext
    {
        public AppointmentDbContext(DbContextOptions<AppointmentDbContext> options)
            : base(options)
        {
        }

        public DbSet<Appointment> Appointments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Appointment>(entity =>
            {
                entity.ToTable("Appointments");

                entity.HasKey(a => a.Id);

                entity.Property(a => a.Id)
                      .IsRequired();

                entity.Property(a => a.PatientId)
                      .IsRequired();

                entity.Property(a => a.DoctorId)
                      .IsRequired();
                      

                entity.Property(a => a.AppointmentDate)
                      .IsRequired();

                entity.Property(a => a.Description)
                      .HasMaxLength(1000)
                      .IsRequired(false);

                entity.Property(a => a.CreatedAt)
                      .IsRequired();

                entity.HasIndex(a => a.PatientId);
                entity.HasIndex(a => a.DoctorId);
                entity.HasIndex(a => a.AppointmentDate);
            });
        }
    }
}
