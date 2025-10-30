using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Moq;
using ragempthree.Application.Interfaces;
using ragempthree.Application.Services;
using ragempthree.Domain.Entities;
using ragempthree.Domain.Repositories;
using Xunit;

namespace ragempthree.Application.Tests.Services
{
    public class StandaloneServiceTests
    {
        private readonly Mock<IAudit_logRepository> _mockAuditLogRepository;
        private readonly Mock<IDepartmentsRepository> _mockDepartmentsRepository;
        private readonly Mock<IEmployee_projectsRepository> _mockEmployeeProjectsRepository;
        private readonly Mock<IEmployeesRepository> _mockEmployeesRepository;
        private readonly Mock<IProjectsRepository> _mockProjectsRepository;
        private readonly StandaloneService _service;

        public StandaloneServiceTests()
        {
            _mockAuditLogRepository = new Mock<IAudit_logRepository>();
            _mockDepartmentsRepository = new Mock<IDepartmentsRepository>();
            _mockEmployeeProjectsRepository = new Mock<IEmployee_projectsRepository>();
            _mockEmployeesRepository = new Mock<IEmployeesRepository>();
            _mockProjectsRepository = new Mock<IProjectsRepository>();

            _service = new StandaloneService(
                _mockAuditLogRepository.Object,
                _mockDepartmentsRepository.Object,
                _mockEmployeeProjectsRepository.Object,
                _mockEmployeesRepository.Object,
                _mockProjectsRepository.Object
            );
        }

        [Fact]
        public async Task GetDeptCountAsync_ReturnsCorrectCount()
        {
            // Arrange
            int deptId = 1;
            var employees = new List<Employee>
            {
                new Employee { EmpId = 1, DepartmentId = 1 },
                new Employee { EmpId = 2, DepartmentId = 1 },
                new Employee { EmpId = 3, DepartmentId = 2 }
            };
            _mockEmployeesRepository.Setup(repo => repo.GetAllAsync()).ReturnsAsync(employees);

            // Act
            var result = await _service.GetDeptCountAsync(deptId);

            // Assert
            Assert.Equal(2, result);
        }

        [Fact]
        public async Task GetTotalSalaryAsync_ReturnsCorrectTotalSalary()
        {
            // Arrange
            int deptId = 1;
            var employees = new List<Employee>
            {
                new Employee { EmpId = 1, DepartmentId = 1, Salary = 50000 },
                new Employee { EmpId = 2, DepartmentId = 1, Salary = 60000 },
                new Employee { EmpId = 3, DepartmentId = 2, Salary = 70000 }
            };
            _mockEmployeesRepository.Setup(repo => repo.GetAllAsync()).ReturnsAsync(employees);

            // Act
            var result = await _service.GetTotalSalaryAsync(deptId);

            // Assert
            Assert.Equal(110000, result);
        }

        [Fact]
        public async Task GetProjectCountAsync_ReturnsCorrectCount()
        {
            // Arrange
            int deptId = 1;
            var projects = new List<Project>
            {
                new Project { ProjectId = 1, DeptId = 1 },
                new Project { ProjectId = 2, DeptId = 1 },
                new Project { ProjectId = 3, DeptId = 2 }
            };
            _mockProjectsRepository.Setup(repo => repo.GetAllAsync()).ReturnsAsync(projects);

            // Act
            var result = await _service.GetProjectCountAsync(deptId);

            // Assert
            Assert.Equal(2, result);
        }

        [Fact]
        public async Task UpdateDeptSalaryAsync_UpdatesSalariesCorrectly()
        {
            // Arrange
            int deptId = 1;
            decimal raisePercentage = 10;
            var employees = new List<Employee>
            {
                new Employee { EmpId = 1, DepartmentId = 1, Salary = 50000 },
                new Employee { EmpId = 2, DepartmentId = 1, Salary = 60000 },
                new Employee { EmpId = 3, DepartmentId = 2, Salary = 70000 }
            };
            _mockEmployeesRepository.Setup(repo => repo.GetAllAsync()).ReturnsAsync(employees);

            // Act
            await _service.UpdateDeptSalaryAsync(deptId, raisePercentage);

            // Assert
            _mockEmployeesRepository.Verify(repo => repo.UpdateAsync(It.Is<Employee>(e => e.EmpId == 1 && e.Salary == 55000)), Times.Once);
            _mockEmployeesRepository.Verify(repo => repo.UpdateAsync(It.Is<Employee>(e => e.EmpId == 2 && e.Salary == 66000)), Times.Once);
        }

        [Fact]
        public async Task UpdateDeptSalaryAsync_ThrowsExceptionForNegativeRaise()
        {
            // Arrange
            int deptId = 1;
            decimal raisePercentage = -5;

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.UpdateDeptSalaryAsync(deptId, raisePercentage));
        }

        [Fact]
        public async Task AssignProjectAsync_AssignsProjectCorrectly()
        {
            // Arrange
            int empId = 1;
            int projectId = 1;

            // Act
            await _service.AssignProjectAsync(empId, projectId);

            // Assert
            _mockEmployeeProjectsRepository.Verify(repo => repo.AddAsync(It.Is<EmployeeProject>(ep => ep.EmpId == empId && ep.ProjectId == projectId)), Times.Once);
        }
    }
}
