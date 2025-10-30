using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Threading.Tasks;
using ragempthree.Application.DTOs;
using ragempthree.Application.Interfaces;
using ragempthree.WebApi.Controllers;
using Xunit;

namespace ragempthree.WebApi.Tests.Controllers
{
    public class DepartmentMgmtPkgControllerTests
    {
        private readonly Mock<IDepartmentMgmtPkgService> _mockService;
        private readonly DepartmentMgmtPkgController _controller;

        public DepartmentMgmtPkgControllerTests()
        {
            _mockService = new Mock<IDepartmentMgmtPkgService>();
            _controller = new DepartmentMgmtPkgController(_mockService.Object);
        }

        [Fact]
        public async Task LogActionAsync_ValidInput_ReturnsOk()
        {
            // Arrange
            int deptId = 1;
            string action = "CREATE";
            string details = "Created department";
            string user = "admin";

            // Act
            var result = await _controller.LogActionAsync(deptId, action, details, user);

            // Assert
            Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.LogActionAsync(deptId, action, details, user), Times.Once);
        }

        [Fact]
        public async Task CreateDepartmentAsync_ValidInput_ReturnsOk()
        {
            // Arrange
            string deptName = "HR";
            string location = "New York";

            // Act
            var result = await _controller.CreateDepartmentAsync(deptName, location);

            // Assert
            Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.CreateDepartmentAsync(deptName, location), Times.Once);
        }

        [Fact]
        public async Task ReadDepartmentAsync_ExistingDepartment_ReturnsOkWithDepartment()
        {
            // Arrange
            int deptId = 1;
            var department = new DepartmentDto { DeptId = deptId, DeptName = "HR", Location = "New York" };
            _mockService.Setup(s => s.ReadDepartmentAsync(deptId)).ReturnsAsync(department);

            // Act
            var result = await _controller.ReadDepartmentAsync(deptId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(department, okResult.Value);
            _mockService.Verify(s => s.ReadDepartmentAsync(deptId), Times.Once);
        }

        [Fact]
        public async Task ReadDepartmentAsync_NonExistingDepartment_ReturnsNotFound()
        {
            // Arrange
            int deptId = 1;
            _mockService.Setup(s => s.ReadDepartmentAsync(deptId)).ReturnsAsync((DepartmentDto)null);

            // Act
            var result = await _controller.ReadDepartmentAsync(deptId);

            // Assert
            Assert.IsType<NotFoundResult>(result);
            _mockService.Verify(s => s.ReadDepartmentAsync(deptId), Times.Once);
        }

        [Fact]
        public async Task UpdateDepartmentAsync_ValidInput_ReturnsOk()
        {
            // Arrange
            int deptId = 1;
            string deptName = "HR";
            string location = "New York";

            // Act
            var result = await _controller.UpdateDepartmentAsync(deptId, deptName, location);

            // Assert
            Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.UpdateDepartmentAsync(deptId, deptName, location), Times.Once);
        }

        [Fact]
        public async Task DeleteDepartmentAsync_ValidInput_ReturnsOk()
        {
            // Arrange
            int deptId = 1;

            // Act
            var result = await _controller.DeleteDepartmentAsync(deptId);

            // Assert
            Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.DeleteDepartmentAsync(deptId), Times.Once);
        }
    }
}
