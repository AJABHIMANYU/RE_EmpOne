using System.Threading.Tasks;
using ragempthree.Application.DTOs;

namespace ragempthree.Application.Interfaces
{
    public interface ISimpleEmployeeMgmtPkgService
    {
        Task LogActionAsync(int empId, string action, string details, string user);
        Task CreateEmployeeAsync(EmployeeDto employeeDto);
        Task<EmployeeDto> ReadEmployeeAsync(int empId);
        Task UpdateEmployeeAsync(EmployeeDto employeeDto);
        Task DeleteEmployeeAsync(int empId);
        Task GiveRaiseAsync(int empId, decimal raiseAmount, string user);
        Task<decimal> CalculateBonusAsync(int empId);
    }
}