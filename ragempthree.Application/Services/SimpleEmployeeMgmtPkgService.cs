using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ragempthree.Application.DTOs;
using ragempthree.Application.Interfaces;
using ragempthree.Domain.Entities;
using ragempthree.Domain.Repositories;

namespace ragempthree.Application.Services
{
    public class SimpleEmployeeMgmtPkgService : ISimpleEmployeeMgmtPkgService
    {
        private readonly IEmployeesRepository _employeesRepository;
        private readonly IAudit_logRepository _auditLogRepository;
        private readonly IEmployee_projectsRepository _employeeProjectsRepository;
        private readonly ILogger<SimpleEmployeeMgmtPkgService> _logger;

        public SimpleEmployeeMgmtPkgService(IEmployeesRepository employeesRepository, IAudit_logRepository auditLogRepository, IEmployee_projectsRepository employeeProjectsRepository, ILogger<SimpleEmployeeMgmtPkgService> logger)
        {
            _employeesRepository = employeesRepository;
            _auditLogRepository = auditLogRepository;
            _employeeProjectsRepository = employeeProjectsRepository;
            _logger = logger;
        }

        public async Task LogActionAsync(int empId, string action, string details, string user)
        {
            var auditLog = new AuditLog
            {
                EmpId = empId,
                Action = action,
                Details = details,
                LogDate = DateTime.UtcNow,
                LogUser = user
            };
            await _auditLogRepository.AddAsync(auditLog);
        }

        public async Task CreateEmployeeAsync(EmployeeDto employeeDto)
        {
            if (employeeDto.Salary < 0)
                throw new ArgumentException("Salary cannot be negative");

            var employee = new Employee
            {
                Name = employeeDto.Name,
                Salary = employeeDto.Salary,
                DepartmentId = employeeDto.DepartmentId
            };

            await _employeesRepository.AddAsync(employee);
            await LogActionAsync(employee.EmpId, "CREATE", $"Created employee {employee.Name} with salary {employee.Salary}", "SYSTEM");
        }

        public async Task<EmployeeDto> ReadEmployeeAsync(int empId)
        {
            var employee = await _employeesRepository.GetByIdAsync(empId);
            if (employee == null)
                throw new ArgumentException($"Employee ID {empId} not found");

            return new EmployeeDto
            {
                EmpId = employee.EmpId,
                Name = employee.Name,
                Salary = employee.Salary,
                DepartmentId = employee.DepartmentId
            };
        }

        public async Task UpdateEmployeeAsync(EmployeeDto employeeDto)
        {
            var employee = await _employeesRepository.GetByIdAsync(employeeDto.EmpId);
            if (employee == null)
                throw new ArgumentException($"Employee ID {employeeDto.EmpId} not found");

            employee.Name = employeeDto.Name;
            employee.DepartmentId = employeeDto.DepartmentId;

            await _employeesRepository.UpdateAsync(employee);
            await LogActionAsync(employee.EmpId, "UPDATE", $"Updated name to {employee.Name} and department to {employee.DepartmentId}", "SYSTEM");
        }

        public async Task DeleteEmployeeAsync(int empId)
        {
            var employee = await _employeesRepository.GetByIdAsync(empId);
            if (employee == null)
                throw new ArgumentException($"Employee ID {empId} not found");

            await _employeeProjectsRepository.DeleteAsync(empId, 0); // Assuming 0 deletes all projects for the employee
            await _employeesRepository.DeleteAsync(empId);
            await LogActionAsync(empId, "DELETE", "Deleted employee", "SYSTEM");
        }

        public async Task GiveRaiseAsync(int empId, decimal raiseAmount, string user)
        {
            if (raiseAmount < 0)
                throw new ArgumentException("Raise amount cannot be negative");

            var employee = await _employeesRepository.GetByIdAsync(empId);
            if (employee == null)
                throw new ArgumentException($"Employee ID {empId} not found");

            employee.Salary += raiseAmount;
            await _employeesRepository.UpdateAsync(employee);
            await LogActionAsync(empId, "RAISE", $"Raised salary for {employee.Name} by {raiseAmount}", user);
        }

        public async Task<decimal> CalculateBonusAsync(int empId)
        {
            var employee = await _employeesRepository.GetByIdAsync(empId);
            if (employee == null)
                return 0;

            var bonus = Math.Min(employee.Salary * 0.10m, 5000);
            return bonus;
        }
    }
}