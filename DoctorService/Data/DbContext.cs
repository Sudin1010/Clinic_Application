using  DoctorService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace DoctorService.Data
{
    public class DoctorDbContext : DbContext
    {
        public DoctorDbContext(DbContextOptions<DoctorDbContext> options)
            : base(options)
        {
        }
        public DbSet<Doctor> Doctors { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Doctor>(entity =>
            {
                entity.HasKey(d => d.Id);
                entity.Property(d => d.FullName)
                      .IsRequired()
                      .HasMaxLength(200);
                entity.Property(d => d.Specialization)
                      .IsRequired()
                      .HasMaxLength(100);
                entity.Property(d => d.Email)
                      .IsRequired()
                      .HasMaxLength(200);
                entity.HasIndex(d => d.Email)
                      .IsUnique();
                entity.Property(d => d.Phone)
                      .IsRequired();
            });
        }
    }
}
