using EmployeeManagementSystem.Services.DTOs;
using EmployeeManagementSystem.Services.Services.Implementations;
using EmployeeManagementSystem.Services.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _service;

        public EmployeesController(IEmployeeService service) => _service = service;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetAll() =>
            Ok(await _service.GetAllEmployeesAsync());

        [HttpGet("{id}")]
        public async Task<ActionResult<EmployeeDto>> GetById(int id)
        {
            var employee = await _service.GetEmployeeByIdAsync(id);
            if (employee == null) return NotFound($"Employee with ID {id} not found.");
            return Ok(employee);
        }

        [HttpPost]
        public async Task<ActionResult<EmployeeDto>> Create(CreateEmployeeDto dto)
        {
            var result = await _service.CreateEmployeeAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPost("bulk")]
        public async Task<IActionResult> BulkInsertEmployees([FromBody] IEnumerable<EmployeeDto> dtos)
        {
            if (dtos == null || !dtos.Any())
                return BadRequest("Payload array collection cannot be empty.");

            try
            {
                var count = await _service.AddBulkEmployeesAsync(dtos);
                return Ok(new { message = $"Successfully imported {count} staff records dynamically." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Batch transaction execution failed: {ex.Message}");
            }
        }

        [HttpDelete("bulk")]
        public async Task<IActionResult> BulkDeleteEmployees([FromBody] IEnumerable<int> ids)
        {
            if (ids == null || !ids.Any())
                return BadRequest("Target ID identifier collection cannot be empty.");

            var success = await _service.DeleteBulkEmployeesAsync(ids);
            if (!success) return BadRequest("Could not execute bulk removal routine.");

            return Ok(new { message = $"Successfully purged {ids.Count()} employee records from the system mapping." });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CreateEmployeeDto dto)
        {
            var updated = await _service.UpdateEmployeeAsync(id, dto);
            if (!updated) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteEmployeeAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
