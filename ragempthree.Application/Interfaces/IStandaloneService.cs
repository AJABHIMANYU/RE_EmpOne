using System.Threading.Tasks;
using ragempthree.Application.DTOs;

namespace ragempthree.Application.Interfaces
{
    public interface IStandaloneService
    {
    }
        Task<int> GetDeptCountAsync(int deptId);

        Task<decimal> GetTotalSalaryAsync(int deptId);

        Task<int> GetProjectCountAsync(int deptId);

        Task UpdateDeptSalaryAsync(int deptId, decimal raisePercentage);

        Task AssignProjectAsync(int empId, int projectId);

        Task ApiTestAsync();
    }
}