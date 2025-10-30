using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ragempthree.Application.DTOs;
using ragempthree.Application.Interfaces;
using ragempthree.Domain.Entities;
using ragempthree.Domain.Repositories;

namespace ragempthree.Application.Services
{
    public class DepartmentMgmtPkgService : IDepartmentMgmtPkgService
    {
        private readonly IDepartmentsRepository _departmentsRepository;
        private readonly IAudit_logRepository _auditLogRepository;
        private readonly IEmployeesRepository _employeesRepository;
        private readonly ILogger<DepartmentMgmtPkgService> _logger;

        public DepartmentMgmtPkgService(IDepartmentsRepository departmentsRepository, IAudit_logRepository auditLogRepository, IEmployeesRepository employeesRepository, ILogger<DepartmentMgmtPkgService> logger)
        {
            _departmentsRepository = departmentsRepository;
            _auditLogRepository = auditLogRepository;
            _employeesRepository = employeesRepository;
            _logger = logger;
        }

        public async Task LogActionAsync(int deptId, string action, string details, string user)
        {
            var auditLog = new AuditLog
            {
                DeptId = deptId,
                Action = action,
                Details = details,
                LogDate = DateTime.UtcNow,
                LogUser = user
            };
            await _auditLogRepository.AddAsync(auditLog);
        }

        public async Task CreateDepartmentAsync(string deptName, string location)
        {
            var department = new Department
            {
                DeptName = deptName,
                Location = location
            };

            await _departmentsRepository.AddAsync(department);
            await LogActionAsync(department.DeptId, "CREATE_DEPT", $"Created department {deptName} at {location}", "SYSTEM");
        }

        public async Task<DepartmentDto> ReadDepartmentAsync(int deptId)
        {
            var department = await _departmentsRepository.GetByIdAsync(deptId);
            if (department == null)
            {
                throw new ArgumentException($"Department ID {deptId} not found");
            }

            return new DepartmentDto
            {
                DeptId = department.DeptId,
                DeptName = department.DeptName,
                Location = department.Location
            };
        }

        public async Task UpdateDepartmentAsync(int deptId, string deptName, string location)
        {
            var department = await _departmentsRepository.GetByIdAsync(deptId);
            if (department == null)
            {
                throw new ArgumentException($"Department ID {deptId} not found");
            }

            department.DeptName = deptName;
            department.Location = location;

            await _departmentsRepository.UpdateAsync(department);
            await LogActionAsync(deptId, "UPDATE_DEPT", $"Updated department to {deptName} at {location}", "SYSTEM");
        }

        public async Task DeleteDepartmentAsync(int deptId)
        {
            var employees = await _employeesRepository.GetAllAsync();
            if (employees.Any(e => e.DepartmentId == deptId))
            {
                throw new ArgumentException("Cannot delete department with existing employees");
            }

            await _departmentsRepository.DeleteAsync(deptId);
            await LogActionAsync(deptId, "DELETE_DEPT", "Deleted department", "SYSTEM");
        }
    }
}