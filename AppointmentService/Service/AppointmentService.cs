using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using AppointmentService.Domain.Entities;
using AppointmentService.Domain.Enum;
using AppointmentService.DTOs;
using AppointmentService.Interfaces;
using Shared.Redis;
using AppointmentService.Data;

namespace AppointmentService.Services
{
    public class AppointmentServices : IAppointmentService
    {
        private readonly AppointmentDbContext _context;
        private readonly IAppointmentRepository _repo;
        private readonly IMapper _mapper;
        private readonly IRedisCacheService _redis;

        public AppointmentServices(
            AppointmentDbContext context,
            IAppointmentRepository repo,
            IMapper mapper,
            IRedisCacheService redis)
        {
            _context = context;
            _repo = repo;
            _mapper = mapper;
            _redis = redis;
        }

        private static string Key_Appointment(Guid id) => $"appointment_{id}";
        private static string Key_DoctorAppointments(Guid id) => $"doctor_appointments_{id}";
        private const string Key_AllAppointments = "appointments_all";

        // ===================== CREATE =========================
        public async Task<AppointmentResponseDto> CreateAppointmentAsync(CreateAppointmentDto dto)
        {
            var appointment = new Appointment(
                dto.PatientId,
                dto.DoctorId,
                dto.AppointmentDate,
                dto.ScheduledAt,
                dto.Description
            );

            await _repo.AddAsync(appointment);
            await _context.SaveChangesAsync();

            await _redis.RemoveAsync(Key_DoctorAppointments(dto.DoctorId));
            await _redis.RemoveAsync(Key_AllAppointments);

            var response = _mapper.Map<AppointmentResponseDto>(appointment);

            await _redis.SetAsync(Key_Appointment(appointment.Id), response, TimeSpan.FromMinutes(30));

            return response;
        }

        // ================== RESCHEDULE ========================
        public async Task<AppointmentResponseDto> RescheduleAppointmentAsync(RescheduleAppointmentDto dto)
        {
            var appointment = await _repo.GetByIdAsync(dto.AppointmentId)
                ?? throw new Exception("Appointment not found");

            appointment.ScheduledAt = dto.NewScheduledAt;
            appointment.Status = AppointmentStatus.Rescheduled;

            _repo.Update(appointment);
            await _context.SaveChangesAsync();

            await _redis.RemoveAsync(Key_Appointment(dto.AppointmentId));
            await _redis.RemoveAsync(Key_DoctorAppointments(appointment.DoctorId));
            await _redis.RemoveAsync(Key_AllAppointments);

            var response = _mapper.Map<AppointmentResponseDto>(appointment);
            await _redis.SetAsync(Key_Appointment(dto.AppointmentId), response, TimeSpan.FromMinutes(30));

            return response;
        }

        // ===================== CANCEL ========================
        public async Task CancelAppointmentAsync(CancelAppointmentDto dto)
        {
            var appointment = await _repo.GetByIdAsync(dto.AppointmentId)
                ?? throw new Exception("Appointment not found");

            appointment.Status = AppointmentStatus.Canceled;

            _repo.Update(appointment);
            await _context.SaveChangesAsync();

            await _redis.RemoveAsync(Key_Appointment(dto.AppointmentId));
            await _redis.RemoveAsync(Key_DoctorAppointments(appointment.DoctorId));
            await _redis.RemoveAsync(Key_AllAppointments);
        }

        // ================= COMPLETE ========================
        public async Task MarkAppointmentCompletedAsync(CompleteAppointmentDto dto)
        {
            var appointment = await _repo.GetByIdAsync(dto.AppointmentId)
                ?? throw new Exception("Appointment not found");

            appointment.Status = AppointmentStatus.Completed;

            _repo.Update(appointment);
            await _context.SaveChangesAsync();

            var response = _mapper.Map<AppointmentResponseDto>(appointment);

            await _redis.SetAsync(Key_Appointment(appointment.Id), response, TimeSpan.FromMinutes(30));
            await _redis.RemoveAsync(Key_AllAppointments);
            await _redis.RemoveAsync(Key_DoctorAppointments(appointment.DoctorId));
        }

        // ============= GET APPOINTMENTS BY DOCTOR ============
        public async Task<IEnumerable<AppointmentResponseDto>> GetDoctorAppointmentsAsync(DoctorAppointmentsQueryDto dto)
        {
            var key = Key_DoctorAppointments(dto.DoctorId);

            var cached = await _redis.GetAsync<IEnumerable<AppointmentResponseDto>>(key);
            if (cached != null)
                return cached;

            var appointments = await _repo.GetByDoctorIdAsync(dto.DoctorId);

            var result = appointments.Select(a => _mapper.Map<AppointmentResponseDto>(a)).ToList();

            await _redis.SetAsync(key, result, TimeSpan.FromMinutes(5));

            return result;
        }

        // ================= GET ALL ===========================
        public async Task<IEnumerable<AppointmentResponseDto>> GetAllAppointmentsAsync()
        {
            var cached = await _redis.GetAsync<IEnumerable<AppointmentResponseDto>>(Key_AllAppointments);
            if (cached != null)
                return cached;

            var appointments = await _repo.GetAllAsync();

            var result = appointments.Select(a => _mapper.Map<AppointmentResponseDto>(a)).ToList();

            await _redis.SetAsync(Key_AllAppointments, result, TimeSpan.FromMinutes(1));

            return result;
        }
    }
}
