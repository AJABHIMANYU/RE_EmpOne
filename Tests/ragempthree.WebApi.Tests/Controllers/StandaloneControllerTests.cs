using Microsoft.AspNetCore.Mvc;
using Moq;
using ragempthree.Application.Interfaces;
using ragempthree.WebApi.Controllers;
using System;
using System.Threading.Tasks;
using Xunit;

namespace ragempthree.WebApi.Tests.Controllers
{
    public class StandaloneControllerTests
    {
        private readonly Mock<IStandaloneService> _mockService;
        private readonly StandaloneController _controller;

        public StandaloneControllerTests()
        {
            _mockService = new Mock<IStandaloneService>();
            _controller = new StandaloneController(_mockService.Object);
        }

        [Fact]
        public async Task GetDeptCount_ValidDeptId_ReturnsOkResultWithCount()
        {
            // Arrange
            int deptId = 1;
            int expectedCount = 5;
            _mockService.Setup(s => s.GetDeptCountAsync(deptId)).ReturnsAsync(expectedCount);

            // Act
            var result = await _controller.GetDeptCount(deptId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedCount, okResult.Value);
            _mockService.Verify(s => s.GetDeptCountAsync(deptId), Times.Once);
        }

        [Fact]
        public async Task GetTotalSalary_ValidDeptId_ReturnsOkResultWithTotalSalary()
        {
            // Arrange
            int deptId = 1;
            decimal expectedTotalSalary = 100000m;
            _mockService.Setup(s => s.GetTotalSalaryAsync(deptId)).ReturnsAsync(expectedTotalSalary);

            // Act
            var result = await _controller.GetTotalSalary(deptId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedTotalSalary, okResult.Value);
            _mockService.Verify(s => s.GetTotalSalaryAsync(deptId), Times.Once);
        }

        [Fact]
        public async Task GetProjectCount_ValidDeptId_ReturnsOkResultWithCount()
        {
            // Arrange
            int deptId = 1;
            int expectedCount = 3;
            _mockService.Setup(s => s.GetProjectCountAsync(deptId)).ReturnsAsync(expectedCount);

            // Act
            var result = await _controller.GetProjectCount(deptId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedCount, okResult.Value);
            _mockService.Verify(s => s.GetProjectCountAsync(deptId), Times.Once);
        }

        [Fact]
        public async Task UpdateDeptSalary_ValidInput_ReturnsNoContent()
        {
            // Arrange
            int deptId = 1;
            decimal raisePercentage = 10m;

            // Act
            var result = await _controller.UpdateDeptSalary(deptId, raisePercentage);

            // Assert
            Assert.IsType<NoContentResult>(result);
            _mockService.Verify(s => s.UpdateDeptSalaryAsync(deptId, raisePercentage), Times.Once);
        }

        [Fact]
        public async Task UpdateDeptSalary_NegativeRaisePercentage_ThrowsException()
        {
            // Arrange
            int deptId = 1;
            decimal raisePercentage = -5m;
            _mockService.Setup(s => s.UpdateDeptSalaryAsync(deptId, raisePercentage)).ThrowsAsync(new ArgumentException("Raise percentage cannot be negative"));

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _controller.UpdateDeptSalary(deptId, raisePercentage));
            _mockService.Verify(s => s.UpdateDeptSalaryAsync(deptId, raisePercentage), Times.Once);
        }

        [Fact]
        public async Task AssignProject_ValidInput_ReturnsNoContent()
        {
            // Arrange
            int empId = 1;
            int projectId = 1;

            // Act
            var result = await _controller.AssignProject(empId, projectId);

            // Assert
            Assert.IsType<NoContentResult>(result);
            _mockService.Verify(s => s.AssignProjectAsync(empId, projectId), Times.Once);
        }

        [Fact]
        public async Task ApiTest_ReturnsOk()
        {
            // Arrange
            _mockService.Setup(s => s.ApiTestAsync()).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.ApiTest();

            // Assert
            Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.ApiTestAsync(), Times.Once);
        }
    }
}
