using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Moq;
using ragempthree.Application.DTOs;
using ragempthree.Application.Interfaces;
using ragempthree.Application.Services;
using ragempthree.Domain.Entities;
using ragempthree.Domain.Repositories;
using Xunit;

namespace ragempthree.Application.Tests.Services
{
    public class DepartmentMgmtPkgServiceTests
    {
        private readonly Mock<IDepartmentsRepository> _mockDepartmentsRepository;
        private readonly Mock<IAudit_logRepository> _mockAuditLogRepository;
        private readonly Mock<IEmployeesRepository> _mockEmployeesRepository;
        private readonly Mock<ILogger<DepartmentMgmtPkgService>> _mockLogger;
        private readonly DepartmentMgmtPkgService _service;

        public DepartmentMgmtPkgServiceTests()
        {
            _mockDepartmentsRepository = new Mock<IDepartmentsRepository>();
            _mockAuditLogRepository = new Mock<IAudit_logRepository>();
            _mockEmployeesRepository = new Mock<IEmployeesRepository>();
            _mockLogger = new Mock<ILogger<DepartmentMgmtPkgService>>();

            _service = new DepartmentMgmtPkgService(
                _mockDepartmentsRepository.Object,
                _mockAuditLogRepository.Object,
                _mockEmployeesRepository.Object,
                _mockLogger.Object
            );
        }

        [Fact]
        public async Task CreateDepartmentAsync_ShouldAddDepartmentAndLogAction()
        {
            // Arrange
            var deptName = "HR";
            var location = "New York";
            var department = new Department { DeptId = 1, DeptName = deptName, Location = location };

            _mockDepartmentsRepository.Setup(repo => repo.AddAsync(It.IsAny<Department>()))
                .Callback<Department>(d => d.DeptId = department.DeptId)
                .Returns(Task.CompletedTask);

            // Act
            await _service.CreateDepartmentAsync(deptName, location);

            // Assert
            _mockDepartmentsRepository.Verify(repo => repo.AddAsync(It.Is<Department>(d => d.DeptName == deptName && d.Location == location)), Times.Once);
            _mockAuditLogRepository.Verify(repo => repo.AddAsync(It.Is<AuditLog>(log => log.Action == "CREATE_DEPT" && log.Details.Contains(deptName))), Times.Once);
        }

        [Fact]
        public async Task ReadDepartmentAsync_ShouldReturnDepartmentDto_WhenDepartmentExists()
        {
            // Arrange
            var deptId = 1;
            var department = new Department { DeptId = deptId, DeptName = "HR", Location = "New York" };

            _mockDepartmentsRepository.Setup(repo => repo.GetByIdAsync(deptId)).ReturnsAsync(department);

            // Act
            var result = await _service.ReadDepartmentAsync(deptId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(deptId, result.DeptId);
            Assert.Equal(department.DeptName, result.DeptName);
            Assert.Equal(department.Location, result.Location);
        }

        [Fact]
        public async Task ReadDepartmentAsync_ShouldThrowArgumentException_WhenDepartmentDoesNotExist()
        {
            // Arrange
            var deptId = 1;

            _mockDepartmentsRepository.Setup(repo => repo.GetByIdAsync(deptId)).ReturnsAsync((Department)null);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.ReadDepartmentAsync(deptId));
        }

        [Fact]
        public async Task UpdateDepartmentAsync_ShouldUpdateDepartmentAndLogAction_WhenDepartmentExists()
        {
            // Arrange
            var deptId = 1;
            var deptName = "Finance";
            var location = "Los Angeles";
            var department = new Department { DeptId = deptId, DeptName = "HR", Location = "New York" };

            _mockDepartmentsRepository.Setup(repo => repo.GetByIdAsync(deptId)).ReturnsAsync(department);
            _mockDepartmentsRepository.Setup(repo => repo.UpdateAsync(It.IsAny<Department>())).Returns(Task.CompletedTask);

            // Act
            await _service.UpdateDepartmentAsync(deptId, deptName, location);

            // Assert
            _mockDepartmentsRepository.Verify(repo => repo.UpdateAsync(It.Is<Department>(d => d.DeptId == deptId && d.DeptName == deptName && d.Location == location)), Times.Once);
            _mockAuditLogRepository.Verify(repo => repo.AddAsync(It.Is<AuditLog>(log => log.Action == "UPDATE_DEPT" && log.Details.Contains(deptName))), Times.Once);
        }

        [Fact]
        public async Task UpdateDepartmentAsync_ShouldThrowArgumentException_WhenDepartmentDoesNotExist()
        {
            // Arrange
            var deptId = 1;
            var deptName = "Finance";
            var location = "Los Angeles";

            _mockDepartmentsRepository.Setup(repo => repo.GetByIdAsync(deptId)).ReturnsAsync((Department)null);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.UpdateDepartmentAsync(deptId, deptName, location));
        }

        [Fact]
        public async Task DeleteDepartmentAsync_ShouldDeleteDepartmentAndLogAction_WhenNoEmployeesExist()
        {
            // Arrange
            var deptId = 1;

            _mockEmployeesRepository.Setup(repo => repo.GetAllAsync()).ReturnsAsync(new List<Employee>());
            _mockDepartmentsRepository.Setup(repo => repo.DeleteAsync(deptId)).Returns(Task.CompletedTask);

            // Act
            await _service.DeleteDepartmentAsync(deptId);

            // Assert
            _mockDepartmentsRepository.Verify(repo => repo.DeleteAsync(deptId), Times.Once);
            _mockAuditLogRepository.Verify(repo => repo.AddAsync(It.Is<AuditLog>(log => log.Action == "DELETE_DEPT" && log.Details.Contains("Deleted department"))), Times.Once);
        }

        [Fact]
        public async Task DeleteDepartmentAsync_ShouldThrowArgumentException_WhenEmployeesExist()
        {
            // Arrange
            var deptId = 1;
            var employees = new List<Employee> { new Employee { EmpId = 1, DepartmentId = deptId } };

            _mockEmployeesRepository.Setup(repo => repo.GetAllAsync()).ReturnsAsync(employees);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteDepartmentAsync(deptId));
        }
    }
}
