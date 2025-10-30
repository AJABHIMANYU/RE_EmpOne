using System.Collections.Generic;
using System.Threading.Tasks;
using ragempthree.Domain.Entities;

namespace ragempthree.Domain.Repositories
{
    public interface IEmployeesRepository
    {
        Task<Employee> GetByIdAsync(int empId);
        Task<IEnumerable<Employee>> GetAllAsync();
        Task AddAsync(Employee employee);
        Task UpdateAsync(Employee employee);
        Task DeleteAsync(int empId);
    }
}