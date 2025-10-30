using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using ragempthree.Application.DTOs;
using ragempthree.Application.Interfaces;

namespace ragempthree.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SimpleEmployeeMgmtPkgController : ControllerBase
    {
        private readonly ISimpleEmployeeMgmtPkgService _employeeService;

        public SimpleEmployeeMgmtPkgController(ISimpleEmployeeMgmtPkgService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpPost("log-action")]
        public async Task<IActionResult> LogActionAsync(int empId, string action, string details, string user)
        {
            await _employeeService.LogActionAsync(empId, action, details, user);
            return Ok();
        }

        [HttpPost("create-employee")]
        public async Task<IActionResult> CreateEmployeeAsync(EmployeeDto employeeDto)
        {
            await _employeeService.CreateEmployeeAsync(employeeDto);
            return Ok();
        }

        [HttpGet("read-employee/{empId}")]
        public async Task<IActionResult> ReadEmployeeAsync(int empId)
        {
            var employee = await _employeeService.ReadEmployeeAsync(empId);
            return Ok(employee);
        }

        [HttpPut("update-employee")]
        public async Task<IActionResult> UpdateEmployeeAsync(EmployeeDto employeeDto)
        {
            await _employeeService.UpdateEmployeeAsync(employeeDto);
            return Ok();
        }

        [HttpDelete("delete-employee/{empId}")]
        public async Task<IActionResult> DeleteEmployeeAsync(int empId)
        {
            await _employeeService.DeleteEmployeeAsync(empId);
            return Ok();
        }

        [HttpPost("give-raise")]
        public async Task<IActionResult> GiveRaiseAsync(int empId, decimal raiseAmount, string user)
        {
            await _employeeService.GiveRaiseAsync(empId, raiseAmount, user);
            return Ok();
        }

        [HttpGet("calculate-bonus/{empId}")]
        public async Task<IActionResult> CalculateBonusAsync(int empId)
        {
            var bonus = await _employeeService.CalculateBonusAsync(empId);
            return Ok(bonus);
        }
    }
}