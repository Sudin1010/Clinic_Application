using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using DoctorService.DTOs;
using DoctorService.Services.Interfaces;


using DoctorService.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace DoctorService.Controllers
{
	[ApiController]
	[Route("api/doctor")]
	public class DoctorController : ControllerBase
	{
		private readonly IDoctorService _doctorService;
		private readonly ILogger<DoctorController> _logger;

		public DoctorController(
			IDoctorService doctorService,
			ILogger<DoctorController> logger)
		{
			_doctorService = doctorService;
			_logger = logger;
		}

		[HttpGet("{id:guid}")]
		[Authorize] // Any authenticated user can view (or restrict to Admin/Receptionist/Doctor if needed)
		public async Task<IActionResult> Get(Guid id)
		{
			try
			{
				var result = await _doctorService.GetDoctorByIdAsync(id);

				if (result == null)
					return BadRequest("Doctor not found");

				return Ok(result);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error occurred while getting doctor with ID: {DoctorId}", id);
				return BadRequest(ex.Message);
			}
		}

		[HttpPost]
        [Authorize(Policy = "AdminOnly")]
		public async Task<IActionResult> Create([FromBody] CreateDoctor dto)
		{
			try
			{
				var result = await _doctorService.CreateDoctorAsync(dto);
				return Ok(result);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error occurred while creating doctor");
				return BadRequest(ex.Message);
			}
		}

		[HttpPut]
        [Authorize(Roles = "Admin,Doctor")] // Admin or the Doctor themselves (needs ID verification logic for strict ownership)
		public async Task<IActionResult> Update([FromBody] UpdateDoctor dto)
		{
			try
			{
				var result = await _doctorService.UpdateDoctorAsync(dto);
				return Ok(result);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error occurred while updating doctor with ID: {DoctorId}", dto.Id);
				return BadRequest(ex.Message);
			}
		}

		[HttpDelete("{id:guid}")]
        [Authorize(Policy = "AdminOnly")]
		public async Task<IActionResult> Delete(Guid id)
		{
			try
			{
				var success = await _doctorService.DeleteDoctorAsync(id);
				if (!success)
					return BadRequest("Delete failed");

				return Ok("Doctor deleted successfully");
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error occurred while deleting doctor with ID: {DoctorId}", id);
				return BadRequest(ex.Message);
			}
		}

	}
}
