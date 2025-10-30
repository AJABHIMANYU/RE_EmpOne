using System;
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
    public class SimpleEmployeeMgmtPkgServiceTests
    {
        private readonly Mock<IEmployeesRepository> _mockEmployeesRepository;
        private readonly Mock<IAudit_logRepository> _mockAuditLogRepository;
        private readonly Mock<IEmployee_projectsRepository> _mockEmployeeProjectsRepository;
        private readonly Mock<ILogger<SimpleEmployeeMgmtPkgService>> _mockLogger;
        private readonly SimpleEmployeeMgmtPkgService _service;

        public SimpleEmployeeMgmtPkgServiceTests()
        {
            _mockEmployeesRepository = new Mock<IEmployeesRepository>();
            _mockAuditLogRepository = new Mock<IAudit_logRepository>();
            _mockEmployeeProjectsRepository = new Mock<IEmployee_projectsRepository>();
            _mockLogger = new Mock<ILogger<SimpleEmployeeMgmtPkgService>>();

            _service = new SimpleEmployeeMgmtPkgService(
                _mockEmployeesRepository.Object,
                _mockAuditLogRepository.Object,
                _mockEmployeeProjectsRepository.Object,
                _mockLogger.Object
            );
        }

        [Fact]
        public async Task CreateEmployeeAsync_ShouldCreateEmployeeAndLogAction()
        {
            // Arrange
            var employeeDto = new EmployeeDto { Name = "John Doe", Salary = 50000, DepartmentId = 1 };
            _mockEmployeesRepository.Setup(repo => repo.AddAsync(It.IsAny<Employee>())).Returns(Task.CompletedTask);

            // Act
            await _service.CreateEmployeeAsync(employeeDto);

            // Assert
            _mockEmployeesRepository.Verify(repo => repo.AddAsync(It.Is<Employee>(e => e.Name == "John Doe" && e.Salary == 50000 && e.DepartmentId == 1)), Times.Once);
            _mockAuditLogRepository.Verify(repo => repo.AddAsync(It.Is<AuditLog>(log => log.Action == "CREATE" && log.Details.Contains("Created employee John Doe"))), Times.Once);
        }

        [Fact]
        public async Task CreateEmployeeAsync_ShouldThrowException_WhenSalaryIsNegative()
        {
            // Arrange
            var employeeDto = new EmployeeDto { Name = "John Doe", Salary = -100, DepartmentId = 1 };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateEmployeeAsync(employeeDto));
        }

        [Fact]
        public async Task ReadEmployeeAsync_ShouldReturnEmployeeDto_WhenEmployeeExists()
        {
            // Arrange
            var employee = new Employee { EmpId = 1, Name = "John Doe", Salary = 50000, DepartmentId = 1 };
            _mockEmployeesRepository.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(employee);

            // Act
            var result = await _service.ReadEmployeeAsync(1);

            // Assert
            Assert.Equal(1, result.EmpId);
            Assert.Equal("John Doe", result.Name);
            Assert.Equal(50000, result.Salary);
            Assert.Equal(1, result.DepartmentId);
        }

        [Fact]
        public async Task ReadEmployeeAsync_ShouldThrowException_WhenEmployeeNotFound()
        {
            // Arrange
            _mockEmployeesRepository.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync((Employee)null);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.ReadEmployeeAsync(1));
        }

        [Fact]
        public async Task UpdateEmployeeAsync_ShouldUpdateEmployeeAndLogAction()
        {
            // Arrange
            var employeeDto = new EmployeeDto { EmpId = 1, Name = "John Doe", DepartmentId = 2 };
            var employee = new Employee { EmpId = 1, Name = "John Doe", Salary = 50000, DepartmentId = 1 };
            _mockEmployeesRepository.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(employee);
            _mockEmployeesRepository.Setup(repo => repo.UpdateAsync(It.IsAny<Employee>())).Returns(Task.CompletedTask);

            // Act
            await _service.UpdateEmployeeAsync(employeeDto);

            // Assert
            _mockEmployeesRepository.Verify(repo => repo.UpdateAsync(It.Is<Employee>(e => e.Name == "John Doe" && e.DepartmentId == 2)), Times.Once);
            _mockAuditLogRepository.Verify(repo => repo.AddAsync(It.Is<AuditLog>(log => log.Action == "UPDATE" && log.Details.Contains("Updated name to John Doe"))), Times.Once);
        }

        [Fact]
        public async Task UpdateEmployeeAsync_ShouldThrowException_WhenEmployeeNotFound()
        {
            // Arrange
            var employeeDto = new EmployeeDto { EmpId = 1, Name = "John Doe", DepartmentId = 2 };
            _mockEmployeesRepository.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync((Employee)null);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.UpdateEmployeeAsync(employeeDto));
        }

        [Fact]
        public async Task DeleteEmployeeAsync_ShouldDeleteEmployeeAndLogAction()
        {
            // Arrange
            var employee = new Employee { EmpId = 1, Name = "John Doe", Salary = 50000, DepartmentId = 1 };
            _mockEmployeesRepository.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(employee);
            _mockEmployeeProjectsRepository.Setup(repo => repo.DeleteAsync(1, 0)).Returns(Task.CompletedTask);
            _mockEmployeesRepository.Setup(repo => repo.DeleteAsync(1)).Returns(Task.CompletedTask);

            // Act
            await _service.DeleteEmployeeAsync(1);

            // Assert
            _mockEmployeeProjectsRepository.Verify(repo => repo.DeleteAsync(1, 0), Times.Once);
            _mockEmployeesRepository.Verify(repo => repo.DeleteAsync(1), Times.Once);
            _mockAuditLogRepository.Verify(repo => repo.AddAsync(It.Is<AuditLog>(log => log.Action == "DELETE" && log.Details.Contains("Deleted employee"))), Times.Once);
        }

        [Fact]
        public async Task DeleteEmployeeAsync_ShouldThrowException_WhenEmployeeNotFound()
        {
            // Arrange
            _mockEmployeesRepository.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync((Employee)null);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteEmployeeAsync(1));
        }

        [Fact]
        public async Task GiveRaiseAsync_ShouldIncreaseSalaryAndLogAction()
        {
            // Arrange
            var employee = new Employee { EmpId = 1, Name = "John Doe", Salary = 50000, DepartmentId = 1 };
            _mockEmployeesRepository.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(employee);
            _mockEmployeesRepository.Setup(repo => repo.UpdateAsync(It.IsAny<Employee>())).Returns(Task.CompletedTask);

            // Act
            await _service.GiveRaiseAsync(1, 5000, "SYSTEM");

            // Assert
            _mockEmployeesRepository.Verify(repo => repo.UpdateAsync(It.Is<Employee>(e => e.Salary == 55000)), Times.Once);
            _mockAuditLogRepository.Verify(repo => repo.AddAsync(It.Is<AuditLog>(log => log.Action == "RAISE" && log.Details.Contains("Raised salary for John Doe by 5000"))), Times.Once);
        }

        [Fact]
        public async Task GiveRaiseAsync_ShouldThrowException_WhenRaiseAmountIsNegative()
        {
            // Arrange
            var employee = new Employee { EmpId = 1, Name = "John Doe", Salary = 50000, DepartmentId = 1 };
            _mockEmployeesRepository.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(employee);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.GiveRaiseAsync(1, -5000, "SYSTEM"));
        }

        [Fact]
        public async Task GiveRaiseAsync_ShouldThrowException_WhenEmployeeNotFound()
        {
            // Arrange
            _mockEmployeesRepository.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync((Employee)null);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.GiveRaiseAsync(1, 5000, "SYSTEM"));
        }

        [Fact]
        public async Task CalculateBonusAsync_ShouldReturnCorrectBonus_WhenEmployeeExists()
        {
            // Arrange
            var employee = new Employee { EmpId = 1, Name = "John Doe", Salary = 50000, DepartmentId = 1 };
            _mockEmployeesRepository.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(employee);

            // Act
            var bonus = await _service.CalculateBonusAsync(1);

            // Assert
            Assert.Equal(5000, bonus); // 10% of 50000 is 5000, which is the max bonus
        }

        [Fact]
        public async Task CalculateBonusAsync_ShouldReturnZero_WhenEmployeeNotFound()
        {
            // Arrange
            _mockEmployeesRepository.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync((Employee)null);

            // Act
            var bonus = await _service.CalculateBonusAsync(1);

            // Assert
            Assert.Equal(0, bonus);
        }
    }
}
