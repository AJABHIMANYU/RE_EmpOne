using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ragempthree.Application.DTOs;
using ragempthree.Application.Interfaces;
using ragempthree.Domain.Entities;
using ragempthree.Domain.Repositories;

namespace ragempthree.Application.Services
{
    public class ProjectMgmtPkgService : IProjectMgmtPkgService
    {
        private readonly IProjectsRepository _projectsRepository;
        private readonly IAudit_logRepository _auditLogRepository;
        private readonly IEmployee_projectsRepository _employeeProjectsRepository;
        private readonly ILogger<ProjectMgmtPkgService> _logger;

        public ProjectMgmtPkgService(IProjectsRepository projectsRepository, IAudit_logRepository auditLogRepository, IEmployee_projectsRepository employeeProjectsRepository, ILogger<ProjectMgmtPkgService> logger)
        {
            _projectsRepository = projectsRepository;
            _auditLogRepository = auditLogRepository;
            _employeeProjectsRepository = employeeProjectsRepository;
            _logger = logger;
        }

        public async Task LogActionAsync(int projectId, string action, string details, string user)
        {
            var auditLog = new AuditLog
            {
                ProjectId = projectId,
                Action = action,
                Details = details,
                LogDate = DateTime.UtcNow,
                LogUser = user
            };
            await _auditLogRepository.AddAsync(auditLog);
        }

        public async Task CreateProjectAsync(string projectName, int deptId)
        {
            try
            {
                var project = new Project
                {
                    ProjectName = projectName,
                    DeptId = deptId
                };
                await _projectsRepository.AddAsync(project);
                await LogActionAsync(project.ProjectId, "CREATE_PROJ", $"Created project {projectName} in dept {deptId}", "SYSTEM");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating project");
                throw new Exception("Error creating project", ex);
            }
        }

        public async Task<ProjectDto> ReadProjectAsync(int projectId)
        {
            try
            {
                var project = await _projectsRepository.GetByIdAsync(projectId);
                if (project == null)
                {
                    throw new ArgumentException($"Project ID {projectId} not found");
                }
                return new ProjectDto
                {
                    ProjectId = project.ProjectId,
                    ProjectName = project.ProjectName,
                    DeptId = project.DeptId
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reading project");
                throw;
            }
        }

        public async Task UpdateProjectAsync(int projectId, string projectName, int deptId)
        {
            try
            {
                var project = await _projectsRepository.GetByIdAsync(projectId);
                if (project == null)
                {
                    throw new ArgumentException($"Project ID {projectId} not found");
                }
                project.ProjectName = projectName;
                project.DeptId = deptId;
                await _projectsRepository.UpdateAsync(project);
                await LogActionAsync(projectId, "UPDATE_PROJ", $"Updated project to {projectName} in dept {deptId}", "SYSTEM");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating project");
                throw;
            }
        }

        public async Task DeleteProjectAsync(int projectId)
        {
            try
            {
                await _employeeProjectsRepository.DeleteAsync(projectId);
                await _projectsRepository.DeleteAsync(projectId);
                await LogActionAsync(projectId, "DELETE_PROJ", "Deleted project", "SYSTEM");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting project");
                throw;
            }
        }

        public async Task AssignEmployeeToProjectAsync(int empId, int projectId)
        {
            try
            {
                var employeeProject = new EmployeeProject
                {
                    EmpId = empId,
                    ProjectId = projectId
                };
                await _employeeProjectsRepository.AddAsync(employeeProject);
                await LogActionAsync(projectId, "ASSIGN_EMP", $"Assigned employee {empId} to project {projectId}", "SYSTEM");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error assigning employee to project");
                throw;
            }
        }

        public async Task RemoveEmployeeFromProjectAsync(int empId, int projectId)
        {
            try
            {
                await _employeeProjectsRepository.DeleteAsync(empId, projectId);
                await LogActionAsync(projectId, "REMOVE_EMP", $"Removed employee {empId} from project {projectId}", "SYSTEM");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing employee from project");
                throw;
            }
        }
    }
}