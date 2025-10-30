using System.Threading.Tasks;
using ragempthree.Application.DTOs;

namespace ragempthree.Application.Interfaces
{
    public interface IProjectMgmtPkgService
    {
        Task LogActionAsync(int projectId, string action, string details, string user);
        Task CreateProjectAsync(string projectName, int deptId);
        Task<ProjectDto> ReadProjectAsync(int projectId);
        Task UpdateProjectAsync(int projectId, string projectName, int deptId);
        Task DeleteProjectAsync(int projectId);
        Task AssignEmployeeToProjectAsync(int empId, int projectId);
        Task RemoveEmployeeFromProjectAsync(int empId, int projectId);
    }
}