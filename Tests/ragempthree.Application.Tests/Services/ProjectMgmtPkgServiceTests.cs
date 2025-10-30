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
    public class ProjectMgmtPkgServiceTests
    {
        private readonly Mock<IProjectsRepository> _mockProjectsRepository;
        private readonly Mock<IAudit_logRepository> _mockAuditLogRepository;
        private readonly Mock<IEmployee_projectsRepository> _mockEmployeeProjectsRepository;
        private readonly Mock<ILogger<ProjectMgmtPkgService>> _mockLogger;
        private readonly ProjectMgmtPkgService _service;

        public ProjectMgmtPkgServiceTests()
        {
            _mockProjectsRepository = new Mock<IProjectsRepository>();
            _mockAuditLogRepository = new Mock<IAudit_logRepository>();
            _mockEmployeeProjectsRepository = new Mock<IEmployee_projectsRepository>();
            _mockLogger = new Mock<ILogger<ProjectMgmtPkgService>>();

            _service = new ProjectMgmtPkgService(
                _mockProjectsRepository.Object,
                _mockAuditLogRepository.Object,
                _mockEmployeeProjectsRepository.Object,
                _mockLogger.Object
            );
        }

        [Fact]
        public async Task CreateProjectAsync_ShouldCreateProjectAndLogAction()
        {
            // Arrange
            var projectName = "New Project";
            var deptId = 1;
            var project = new Project { ProjectId = 1, ProjectName = projectName, DeptId = deptId };

            _mockProjectsRepository.Setup(repo => repo.AddAsync(It.IsAny<Project>()))
                .Returns(Task.CompletedTask)
                .Callback<Project>(p => p.ProjectId = project.ProjectId);

            // Act
            await _service.CreateProjectAsync(projectName, deptId);

            // Assert
            _mockProjectsRepository.Verify(repo => repo.AddAsync(It.Is<Project>(p => p.ProjectName == projectName && p.DeptId == deptId)), Times.Once);
            _mockAuditLogRepository.Verify(log => log.AddAsync(It.Is<AuditLog>(a => a.Action == "CREATE_PROJ" && a.Details.Contains(projectName))), Times.Once);
        }

        [Fact]
        public async Task CreateProjectAsync_ShouldLogErrorWhenExceptionThrown()
        {
            // Arrange
            var projectName = "New Project";
            var deptId = 1;

            _mockProjectsRepository.Setup(repo => repo.AddAsync(It.IsAny<Project>()))
                .ThrowsAsync(new Exception("Database error"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<Exception>(() => _service.CreateProjectAsync(projectName, deptId));
            Assert.Equal("Error creating project", exception.Message);
            _mockLogger.Verify(logger => logger.LogError(It.IsAny<Exception>(), "Error creating project"), Times.Once);
        }

        [Fact]
        public async Task ReadProjectAsync_ShouldReturnProjectDto_WhenProjectExists()
        {
            // Arrange
            var projectId = 1;
            var project = new Project { ProjectId = projectId, ProjectName = "Existing Project", DeptId = 1 };

            _mockProjectsRepository.Setup(repo => repo.GetByIdAsync(projectId)).ReturnsAsync(project);

            // Act
            var result = await _service.ReadProjectAsync(projectId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(projectId, result.ProjectId);
            Assert.Equal(project.ProjectName, result.ProjectName);
            Assert.Equal(project.DeptId, result.DeptId);
        }

        [Fact]
        public async Task ReadProjectAsync_ShouldThrowArgumentException_WhenProjectDoesNotExist()
        {
            // Arrange
            var projectId = 1;

            _mockProjectsRepository.Setup(repo => repo.GetByIdAsync(projectId)).ReturnsAsync((Project)null);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.ReadProjectAsync(projectId));
            Assert.Equal($"Project ID {projectId} not found", exception.Message);
        }

        [Fact]
        public async Task UpdateProjectAsync_ShouldUpdateProjectAndLogAction_WhenProjectExists()
        {
            // Arrange
            var projectId = 1;
            var projectName = "Updated Project";
            var deptId = 2;
            var project = new Project { ProjectId = projectId, ProjectName = "Old Project", DeptId = 1 };

            _mockProjectsRepository.Setup(repo => repo.GetByIdAsync(projectId)).ReturnsAsync(project);
            _mockProjectsRepository.Setup(repo => repo.UpdateAsync(It.IsAny<Project>())).Returns(Task.CompletedTask);

            // Act
            await _service.UpdateProjectAsync(projectId, projectName, deptId);

            // Assert
            _mockProjectsRepository.Verify(repo => repo.UpdateAsync(It.Is<Project>(p => p.ProjectId == projectId && p.ProjectName == projectName && p.DeptId == deptId)), Times.Once);
            _mockAuditLogRepository.Verify(log => log.AddAsync(It.Is<AuditLog>(a => a.Action == "UPDATE_PROJ" && a.Details.Contains(projectName))), Times.Once);
        }

        [Fact]
        public async Task UpdateProjectAsync_ShouldThrowArgumentException_WhenProjectDoesNotExist()
        {
            // Arrange
            var projectId = 1;
            var projectName = "Updated Project";
            var deptId = 2;

            _mockProjectsRepository.Setup(repo => repo.GetByIdAsync(projectId)).ReturnsAsync((Project)null);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.UpdateProjectAsync(projectId, projectName, deptId));
            Assert.Equal($"Project ID {projectId} not found", exception.Message);
        }

        [Fact]
        public async Task DeleteProjectAsync_ShouldDeleteProjectAndLogAction_WhenProjectExists()
        {
            // Arrange
            var projectId = 1;

            _mockEmployeeProjectsRepository.Setup(repo => repo.DeleteAsync(projectId)).Returns(Task.CompletedTask);
            _mockProjectsRepository.Setup(repo => repo.DeleteAsync(projectId)).Returns(Task.CompletedTask);

            // Act
            await _service.DeleteProjectAsync(projectId);

            // Assert
            _mockEmployeeProjectsRepository.Verify(repo => repo.DeleteAsync(projectId), Times.Once);
            _mockProjectsRepository.Verify(repo => repo.DeleteAsync(projectId), Times.Once);
            _mockAuditLogRepository.Verify(log => log.AddAsync(It.Is<AuditLog>(a => a.Action == "DELETE_PROJ" && a.Details.Contains("Deleted project"))), Times.Once);
        }

        [Fact]
        public async Task AssignEmployeeToProjectAsync_ShouldAssignEmployeeAndLogAction()
        {
            // Arrange
            var empId = 1;
            var projectId = 1;
            var employeeProject = new EmployeeProject { EmpId = empId, ProjectId = projectId };

            _mockEmployeeProjectsRepository.Setup(repo => repo.AddAsync(It.IsAny<EmployeeProject>())).Returns(Task.CompletedTask);

            // Act
            await _service.AssignEmployeeToProjectAsync(empId, projectId);

            // Assert
            _mockEmployeeProjectsRepository.Verify(repo => repo.AddAsync(It.Is<EmployeeProject>(ep => ep.EmpId == empId && ep.ProjectId == projectId)), Times.Once);
            _mockAuditLogRepository.Verify(log => log.AddAsync(It.Is<AuditLog>(a => a.Action == "ASSIGN_EMP" && a.Details.Contains(empId.ToString()))), Times.Once);
        }

        [Fact]
        public async Task RemoveEmployeeFromProjectAsync_ShouldRemoveEmployeeAndLogAction()
        {
            // Arrange
            var empId = 1;
            var projectId = 1;

            _mockEmployeeProjectsRepository.Setup(repo => repo.DeleteAsync(empId, projectId)).Returns(Task.CompletedTask);

            // Act
            await _service.RemoveEmployeeFromProjectAsync(empId, projectId);

            // Assert
            _mockEmployeeProjectsRepository.Verify(repo => repo.DeleteAsync(empId, projectId), Times.Once);
            _mockAuditLogRepository.Verify(log => log.AddAsync(It.Is<AuditLog>(a => a.Action == "REMOVE_EMP" && a.Details.Contains(empId.ToString()))), Times.Once);
        }
    }
}
