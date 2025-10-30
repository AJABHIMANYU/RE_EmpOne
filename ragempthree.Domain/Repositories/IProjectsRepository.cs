using System.Collections.Generic;
using System.Threading.Tasks;
using ragempthree.Domain.Entities;

namespace ragempthree.Domain.Repositories
{
    public interface IProjectsRepository
    {
        Task<Project> GetByIdAsync(int projectId);
        Task<IEnumerable<Project>> GetAllAsync();
        Task AddAsync(Project project);
        Task UpdateAsync(Project project);
        Task DeleteAsync(int projectId);
    }
}