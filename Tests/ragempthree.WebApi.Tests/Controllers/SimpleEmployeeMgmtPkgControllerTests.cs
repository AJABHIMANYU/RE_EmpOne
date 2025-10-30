using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Moq;
using ragempthree.Application.DTOs;
using ragempthree.Application.Interfaces;
using ragempthree.WebApi.Controllers;
using Xunit;

namespace ragempthree.WebApi.Tests.Controllers
{
    public class SimpleEmployeeMgmtPkgControllerTests
    {
        private readonly Mock<ISimpleEmployeeMgmtPkgService> _mockService;
        private readonly SimpleEmployeeMgmtPkgController _controller;

        public SimpleEmployeeMgmtPkgControllerTests()
        {
            _mockService = new Mock<ISimpleEmployeeMgmtPkgService>();
            _controller = new SimpleEmployeeMgmtPkgController(_mockService.Object);
        }

        [Fact]
        public async Task LogActionAsync_ValidInput_ReturnsOk()
        {
            // Arrange
            int empId = 1;
            string action = "CREATE";
            string details = "Created employee";
            string user = "testUser";

            // Act
            var result = await _controller.LogActionAsync(empId, action, details, user);

            // Assert
            Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.LogActionAsync(empId, action, details, user), Times.Once);
        }

        [Fact]
        public async Task CreateEmployeeAsync_ValidInput_ReturnsOk()
        {
            // Arrange
            var employeeDto = new EmployeeDto { EmpId = 1, Name = "John Doe", Salary = 50000, DeptId = 1 };

            // Act
            var result = await _controller.CreateEmployeeAsync(employeeDto);

            // Assert
            Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.CreateEmployeeAsync(employeeDto), Times.Once);
        }

        [Fact]
        public async Task ReadEmployeeAsync_ValidId_ReturnsOkWithEmployee()
        {
            // Arrange
            int empId = 1;
            var expectedEmployee = new EmployeeDto { EmpId = empId, Name = "John Doe", Salary = 50000, DeptId = 1 };
            _mockService.Setup(s => s.ReadEmployeeAsync(empId)).ReturnsAsync(expectedEmployee);

            // Act
            var result = await _controller.ReadEmployeeAsync(empId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedEmployee, okResult.Value);
            _mockService.Verify(s => s.ReadEmployeeAsync(empId), Times.Once);
        }

        [Fact]
        public async Task UpdateEmployeeAsync_ValidInput_ReturnsOk()
        {
            // Arrange
            var employeeDto = new EmployeeDto { EmpId = 1, Name = "John Doe", Salary = 55000, DeptId = 1 };

            // Act
            var result = await _controller.UpdateEmployeeAsync(employeeDto);

            // Assert
            Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.UpdateEmployeeAsync(employeeDto), Times.Once);
        }

        [Fact]
        public async Task DeleteEmployeeAsync_ValidId_ReturnsOk()
        {
            // Arrange
            int empId = 1;

            // Act
            var result = await _controller.DeleteEmployeeAsync(empId);

            // Assert
            Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.DeleteEmployeeAsync(empId), Times.Once);
        }

        [Fact]
        public async Task GiveRaiseAsync_ValidInput_ReturnsOk()
        {
            // Arrange
            int empId = 1;
            decimal raiseAmount = 5000;
            string user = "testUser";

            // Act
            var result = await _controller.GiveRaiseAsync(empId, raiseAmount, user);

            // Assert
            Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.GiveRaiseAsync(empId, raiseAmount, user), Times.Once);
        }

        [Fact]
        public async Task CalculateBonusAsync_ValidId_ReturnsOkWithBonus()
        {
            // Arrange
            int empId = 1;
            decimal expectedBonus = 5000;
            _mockService.Setup(s => s.CalculateBonusAsync(empId)).ReturnsAsync(expectedBonus);

            // Act
            var result = await _controller.CalculateBonusAsync(empId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedBonus, okResult.Value);
            _mockService.Verify(s => s.CalculateBonusAsync(empId), Times.Once);
        }

        [Fact]
        public async Task ReadEmployeeAsync_InvalidId_ReturnsBadRequest()
        {
            // Arrange
            int empId = 999;
            _mockService.Setup(s => s.ReadEmployeeAsync(empId)).ThrowsAsync(new Exception("Employee not found"));

            // Act
            var result = await _controller.ReadEmployeeAsync(empId);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
            _mockService.Verify(s => s.ReadEmployeeAsync(empId), Times.Once);
        }

        [Fact]
        public async Task GiveRaiseAsync_NegativeRaiseAmount_ReturnsBadRequest()
        {
            // Arrange
            int empId = 1;
            decimal raiseAmount = -5000;
            string user = "testUser";
            _mockService.Setup(s => s.GiveRaiseAsync(empId, raiseAmount, user)).ThrowsAsync(new Exception("Raise amount cannot be negative"));

            // Act
            var result = await _controller.GiveRaiseAsync(empId, raiseAmount, user);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
            _mockService.Verify(s => s.GiveRaiseAsync(empId, raiseAmount, user), Times.Once);
        }
    }
}
