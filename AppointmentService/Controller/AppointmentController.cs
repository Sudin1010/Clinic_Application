using AppointmentService.DTOs;
using AppointmentService.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace AppointmentService.Controller
{
    [ApiController]
    [Route("api/appointments")]
    public class AppointmentController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;
        private readonly ILogger<AppointmentController> _logger;

        public AppointmentController(
            IAppointmentService appointmentService,
            ILogger<AppointmentController> logger)
        {
            _appointmentService = appointmentService;
            _logger = logger;
        }

        // ---------------- Receptionist ----------------

        [HttpPost("create")]
        [Authorize(Policy = "ReceptionistPolicy")]
        public async Task<IActionResult> Create([FromBody] CreateAppointmentDto dto)
        {
            try
            {
                var result = await _appointmentService.CreateAppointmentAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating appointment");
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("reschedule")]
        [Authorize(Policy = "ReceptionistPolicy")]
        public async Task<IActionResult> Reschedule([FromBody] RescheduleAppointmentDto dto)
        {
            try
            {
                var result = await _appointmentService.RescheduleAppointmentAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error rescheduling appointment");
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("cancel")]
        [Authorize(Roles = "Receptionist,Admin")]
        public async Task<IActionResult> Cancel([FromBody] CancelAppointmentDto dto)
        {
            try
            {
                await _appointmentService.CancelAppointmentAsync(dto);
                return Ok(new { message = "Appointment canceled successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error canceling appointment");
                return BadRequest(new { message = ex.Message });
            }
        }

        // ---------------- Doctor ----------------

        [HttpGet("doctor/{doctorId}")]
        [Authorize(Policy = "DoctorPolicy")]
        public async Task<IActionResult> GetDoctorAppointments(Guid doctorId)
        {
            try
            {
                var result = await _appointmentService
                    .GetDoctorAppointmentsAsync(new DoctorAppointmentsQueryDto
                    {
                        DoctorId = doctorId
                    });

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching doctor appointments");
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("complete")]
        [Authorize(Policy = "DoctorPolicy")]
        public async Task<IActionResult> MarkCompleted([FromBody] CompleteAppointmentDto dto)
        {
            try
            {
                await _appointmentService.MarkAppointmentCompletedAsync(dto);
                return Ok(new { message = "Appointment marked as completed" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error completing appointment");
                return BadRequest(new { message = ex.Message });
            }
        }

        // ---------------- Admin ----------------

        [HttpGet("all")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await _appointmentService
                    .GetAllAppointmentsAsync();

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching appointments");
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
