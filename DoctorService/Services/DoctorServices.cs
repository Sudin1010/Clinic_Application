using AutoMapper;
using DoctorService.Domain.Entities;
using DoctorService.DTOs;
using DoctorService.Repository.Interface;
using DoctorService.Services.Interfaces;
using Shared.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DoctorService.Services
{
    public class DoctorServices : IDoctorService
    {
        private readonly IDoctorRepository _doctorRepository;
        private readonly IMapper _mapper;
        private readonly IRedisCacheService _redis;

        public DoctorServices(
            IDoctorRepository doctorRepository,
            IMapper mapper,
            IRedisCacheService redis)
        {
            _doctorRepository = doctorRepository;
            _mapper = mapper;
            _redis = redis;
        }

        // =====================================================
        // =============== REDIS KEY HELPERS ===================
        // =====================================================

        private static string Key_Doctor(Guid id) => $"doctor_{id}";
        private const string Key_AllDoctors = "doctors_all";


        // =====================================================
        // ===================== CREATE =========================
        // =====================================================
        public async Task<DoctorResponse> CreateDoctorAsync(CreateDoctor createDoctor)
        {
            var doctor = _mapper.Map<Doctor>(createDoctor);

            await _doctorRepository.AddAsync(doctor);

            var result = _mapper.Map<DoctorResponse>(doctor);

            // Invalidate list cache
            await _redis.RemoveAsync(Key_AllDoctors);

            // Cache newly created doctor
            await _redis.SetAsync(Key_Doctor(doctor.Id), result, TimeSpan.FromHours(1));

            return result;
        }


        // =====================================================
        // ================= GET BY ID =========================
        // =====================================================
        public async Task<DoctorResponse?> GetDoctorByIdAsync(Guid id)
        {
            var key = Key_Doctor(id);

            // 1. Try Redis first
            var cached = await _redis.GetAsync<DoctorResponse>(key);
            if (cached != null)
                return cached;

            // 2. Query DB
            var doctor = await _doctorRepository.GetByIdAsync(id);
            if (doctor == null)
                return null;

            var result = _mapper.Map<DoctorResponse>(doctor);

            // 3. Cache for future
            await _redis.SetAsync(key, result, TimeSpan.FromHours(1));

            return result;
        }


        // =====================================================
        // =============== GET ALL DOCTORS =====================
        // =====================================================
        public async Task<IEnumerable<DoctorResponse>> GetAllDoctorsAsync()
        {
            const string key = Key_AllDoctors;

            // 1. Try cache
            var cached = await _redis.GetAsync<IEnumerable<DoctorResponse>>(key);
            if (cached != null)
                return cached;

            // 2. DB
            var doctors = await _doctorRepository.GetAllAsync();
            var result = doctors.Select(d => _mapper.Map<DoctorResponse>(d)).ToList();

            // 3. Cache list
            await _redis.SetAsync(key, result, TimeSpan.FromMinutes(5));

            return result;
        }


        // =====================================================
        // ===================== UPDATE =========================
        // =====================================================
        public async Task<DoctorResponse> UpdateDoctorAsync(UpdateDoctor updateDoctor)
        {
            var doctor = await _doctorRepository.GetByIdAsync(updateDoctor.Id);
            if (doctor == null)
                throw new Exception("Doctor not found");

            doctor.SetName(updateDoctor.FullName);
            doctor.SetSpecialization(updateDoctor.Specialization);
            doctor.SetEmail(updateDoctor.Email);
            doctor.SetPhone(updateDoctor.Phone);

            _doctorRepository.Update(doctor);

            var result = _mapper.Map<DoctorResponse>(doctor);

            // Invalidate caches
            await _redis.RemoveAsync(Key_Doctor(doctor.Id));
            await _redis.RemoveAsync(Key_AllDoctors);

            // Cache the updated doctor
            await _redis.SetAsync(Key_Doctor(doctor.Id), result, TimeSpan.FromHours(1));

            return result;
        }


        // =====================================================
        // ===================== DELETE =========================
        // =====================================================
        public async Task<bool> DeleteDoctorAsync(Guid id)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id)
                ?? throw new Exception("Doctor not found");

            _doctorRepository.Delete(doctor);

            // Invalidate caches
            await _redis.RemoveAsync(Key_Doctor(id));
            await _redis.RemoveAsync(Key_AllDoctors);

            return true;
        }
    }
}
