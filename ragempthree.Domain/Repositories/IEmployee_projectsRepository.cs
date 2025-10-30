using System.Collections.Generic;
using System.Threading.Tasks;
using ragempthree.Domain.Entities;

namespace ragempthree.Domain.Repositories
{
    public interface IEmployee_projectsRepository
    {
        Task<EmployeeProject> GetByIdAsync(int empId, int projectId);
        Task<IEnumerable<EmployeeProject>> GetAllAsync();
        Task AddAsync(EmployeeProject employeeProject);
        Task UpdateAsync(EmployeeProject employeeProject);
        Task DeleteAsync(int empId, int projectId);
    }
}