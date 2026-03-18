using EmployeeManagemnetAPI.Models;
using EmployeeManagemnetAPI.Services.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EmployeeManagemnetAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]  // Fixed missing slash
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet("All")]
        public async Task<IActionResult> GetEmployees()
        {
            var employees = await _employeeService.GetEmployees();
            if (employees == null || !employees.Any())
                return NotFound("No employees found.");
            return Ok(employees);
        }

        [HttpGet("id")]
        public async Task<IActionResult> GetEmployee([FromQuery] int id)
        {
            var employee = await _employeeService.GetEmployeeById(id);
            if (employee == null)
                return NotFound("Employee not found.");
            return Ok(employee);
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployee([FromBody] Employee employee)
        {
            if (employee == null)
                return BadRequest("Employee data is null.");

            var createdEmployee = await _employeeService.CreateEmployee(employee);
            return CreatedAtAction(nameof(GetEmployee), new { id = createdEmployee.Id }, createdEmployee);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] Employee employee)
        {
            if (employee == null || id != employee.Id)
                return BadRequest("Employee ID mismatch or data is null.");

            var existing = await _employeeService.GetEmployeeById(id);
            if (existing == null)
                return NotFound("Employee not found.");

            var updated = await _employeeService.UpdateEmployee(employee);
            if (!updated)
                return StatusCode(500, "Update failed.");

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var existing = await _employeeService.GetEmployeeById(id);
            if (existing == null)
                return NotFound("Employee not found.");

            var deleted = await _employeeService.DeleteEmployee(id);
            if (!deleted)
                return StatusCode(500, "Delete failed.");

            return NoContent();
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchEmployee(int id, [FromBody] EmployeePatchRequest patchRequest)
        {
            if (patchRequest == null)
                return BadRequest("Patch data is null.");

            var existing = await _employeeService.GetEmployeeById(id);
            if (existing == null)
                return NotFound("Employee not found.");

            var patched = await _employeeService.PatchEmployee(id, patchRequest);
            if (!patched)
                return StatusCode(500, "Patch update failed.");

            return NoContent();
        }
    }
}