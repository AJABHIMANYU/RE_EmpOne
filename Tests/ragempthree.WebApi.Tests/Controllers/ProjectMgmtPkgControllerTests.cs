using Microsoft.AspNetCore.Mvc;
using Moq;
using ragempthree.Application.Interfaces;
using ragempthree.Application.DTOs;
using ragempthree.WebApi.Controllers;
using System.Threading.Tasks;
using Xunit;

namespace ragempthree.WebApi.Tests.Controllers
{
    public class ProjectMgmtPkgControllerTests
    {
        private readonly Mock<IProjectMgmtPkgService> _mockService;
        private readonly ProjectMgmtPkgController _controller;

        public ProjectMgmtPkgControllerTests()
        {
            _mockService = new Mock<IProjectMgmtPkgService>();
            _controller = new ProjectMgmtPkgController(_mockService.Object);
        }

        [Fact]
        public async Task LogActionAsync_ValidInput_ReturnsOk()
        {
            // Arrange
            int projectId = 1;
            string action = "CREATE";
            string details = "Created project";
            string user = "testUser";

            // Act
            var result = await _controller.LogActionAsync(projectId, action, details, user);

            // Assert
            var okResult = Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.LogActionAsync(projectId, action, details, user), Times.Once);
        }

        [Fact]
        public async Task CreateProjectAsync_ValidInput_ReturnsOk()
        {
            // Arrange
            string projectName = "New Project";
            int deptId = 1;

            // Act
            var result = await _controller.CreateProjectAsync(projectName, deptId);

            // Assert
            var okResult = Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.CreateProjectAsync(projectName, deptId), Times.Once);
        }

        [Fact]
        public async Task ReadProjectAsync_ValidProjectId_ReturnsOkWithProject()
        {
            // Arrange
            int projectId = 1;
            var expectedProject = new ProjectDto { ProjectId = projectId, ProjectName = "Test Project", DeptId = 1 };
            _mockService.Setup(s => s.ReadProjectAsync(projectId)).ReturnsAsync(expectedProject);

            // Act
            var result = await _controller.ReadProjectAsync(projectId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var project = Assert.IsType<ProjectDto>(okResult.Value);
            Assert.Equal(expectedProject.ProjectId, project.ProjectId);
            Assert.Equal(expectedProject.ProjectName, project.ProjectName);
            Assert.Equal(expectedProject.DeptId, project.DeptId);
            _mockService.Verify(s => s.ReadProjectAsync(projectId), Times.Once);
        }

        [Fact]
        public async Task UpdateProjectAsync_ValidInput_ReturnsOk()
        {
            // Arrange
            int projectId = 1;
            string projectName = "Updated Project";
            int deptId = 2;

            // Act
            var result = await _controller.UpdateProjectAsync(projectId, projectName, deptId);

            // Assert
            var okResult = Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.UpdateProjectAsync(projectId, projectName, deptId), Times.Once);
        }

        [Fact]
        public async Task DeleteProjectAsync_ValidProjectId_ReturnsOk()
        {
            // Arrange
            int projectId = 1;

            // Act
            var result = await _controller.DeleteProjectAsync(projectId);

            // Assert
            var okResult = Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.DeleteProjectAsync(projectId), Times.Once);
        }

        [Fact]
        public async Task AssignEmployeeToProjectAsync_ValidInput_ReturnsOk()
        {
            // Arrange
            int empId = 1;
            int projectId = 1;

            // Act
            var result = await _controller.AssignEmployeeToProjectAsync(empId, projectId);

            // Assert
            var okResult = Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.AssignEmployeeToProjectAsync(empId, projectId), Times.Once);
        }

        [Fact]
        public async Task RemoveEmployeeFromProjectAsync_ValidInput_ReturnsOk()
        {
            // Arrange
            int empId = 1;
            int projectId = 1;

            // Act
            var result = await _controller.RemoveEmployeeFromProjectAsync(empId, projectId);

            // Assert
            var okResult = Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.RemoveEmployeeFromProjectAsync(empId, projectId), Times.Once);
        }
    }
}
