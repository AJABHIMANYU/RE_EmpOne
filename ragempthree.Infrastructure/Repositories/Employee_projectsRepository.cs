using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ragempthree.Domain.Entities;
using ragempthree.Domain.Repositories;
using ragempthree.Infrastructure;

namespace ragempthree.Infrastructure.Repositories
{
    public class Employee_projectsRepository : IEmployee_projectsRepository
    {
        private readonly ApplicationDbContext _context;

        public Employee_projectsRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<EmployeeProject> GetByIdAsync(int empId, int projectId)
        {
            return await _context.EmployeeProjects.FindAsync(empId, projectId);
        }

        public async Task<IEnumerable<EmployeeProject>> GetAllAsync()
        {
            return await _context.EmployeeProjects.ToListAsync();
        }

        public async Task AddAsync(EmployeeProject employeeProject)
        {
            await _context.EmployeeProjects.AddAsync(employeeProject);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(EmployeeProject employeeProject)
        {
            _context.EmployeeProjects.Update(employeeProject);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int empId, int projectId)
        {
            var employeeProject = await GetByIdAsync(empId, projectId);
            if (employeeProject != null)
            {
                _context.EmployeeProjects.Remove(employeeProject);
                await _context.SaveChangesAsync();
            }
        }
    }
}