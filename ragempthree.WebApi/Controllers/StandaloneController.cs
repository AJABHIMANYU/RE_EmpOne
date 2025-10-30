using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using ragempthree.Application.Interfaces;

namespace ragempthree.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StandaloneController : ControllerBase
    {
        private readonly IStandaloneService _standaloneService;

        public StandaloneController(IStandaloneService standaloneService)
        {
            _standaloneService = standaloneService;
        }

        [HttpGet("get-dept-count/{deptId}")]
        public async Task<IActionResult> GetDeptCount(int deptId)
        {
            var count = await _standaloneService.GetDeptCountAsync(deptId);
            return Ok(count);
        }

        [HttpGet("get-total-salary/{deptId}")]
        public async Task<IActionResult> GetTotalSalary(int deptId)
        {
            var totalSalary = await _standaloneService.GetTotalSalaryAsync(deptId);
            return Ok(totalSalary);
        }

        [HttpGet("get-project-count/{deptId}")]
        public async Task<IActionResult> GetProjectCount(int deptId)
        {
            var count = await _standaloneService.GetProjectCountAsync(deptId);
            return Ok(count);
        }

        [HttpPut("update-dept-salary")]
        public async Task<IActionResult> UpdateDeptSalary([FromQuery] int deptId, [FromQuery] decimal raisePercentage)
        {
            await _standaloneService.UpdateDeptSalaryAsync(deptId, raisePercentage);
            return NoContent();
        }

        [HttpPost("assign-project")]
        public async Task<IActionResult> AssignProject([FromQuery] int empId, [FromQuery] int projectId)
        {
            await _standaloneService.AssignProjectAsync(empId, projectId);
            return NoContent();
        }

        [HttpPost("api-test")]
        public async Task<IActionResult> ApiTest()
        {
            await _standaloneService.ApiTestAsync();
            return Ok();
        }
    }
}