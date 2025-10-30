using System;
using System.Linq;
using System.Threading.Tasks;
using ragempthree.Application.DTOs;
using ragempthree.Application.Interfaces;
using ragempthree.Domain.Entities;
using ragempthree.Domain.Repositories;

namespace ragempthree.Application.Services
{
    public class StandaloneService : IStandaloneService
    {
        private readonly IAudit_logRepository _audit_logrepository;
        private readonly IDepartmentsRepository _departmentsrepository;
        private readonly IEmployee_projectsRepository _employee_projectsrepository;
        private readonly IEmployeesRepository _employeesrepository;
        private readonly IProjectsRepository _projectsrepository;

        public StandaloneService(IAudit_logRepository audit_logrepository, IDepartmentsRepository departmentsrepository, IEmployee_projectsRepository employee_projectsrepository, IEmployeesRepository employeesrepository, IProjectsRepository projectsrepository)
        {
            _audit_logrepository = audit_logrepository;
            _departmentsrepository = departmentsrepository;
            _employee_projectsrepository = employee_projectsrepository;
            _employeesrepository = employeesrepository;
            _projectsrepository = projectsrepository;
        }
    }
        public async Task<int> GetDeptCountAsync(int deptId)
{
    return await ExecuteAsync(async () =>
    {
        var employees = await _employeesRepository.GetAllAsync();
        return employees.Count(e => e.DepartmentId == deptId);
    });
}

        public async Task<decimal> GetTotalSalaryAsync(int deptId)
{
    return await ExecuteAsync(async () =>
    {
        var employees = await _employeesRepository.GetAllAsync();
        return employees.Where(e => e.DepartmentId == deptId).Sum(e => e.Salary);
    });
}

        public async Task<int> GetProjectCountAsync(int deptId)
{
    return await ExecuteAsync(async () =>
    {
        var projects = await _projectsRepository.GetAllAsync();
        return projects.Count(p => p.DeptId == deptId);
    });
}

        public async Task UpdateDeptSalaryAsync(int deptId, decimal raisePercentage)
{
    ThrowIf(raisePercentage < 0, "Raise percentage cannot be negative", nameof(raisePercentage));
    await ExecuteAsync(async () =>
    {
        var employees = await _employeesRepository.GetAllAsync();
        foreach (var employee in employees.Where(e => e.DepartmentId == deptId))
        {
            employee.Salary *= (1 + raisePercentage / 100);
            await _employeesRepository.UpdateAsync(employee);
        }
    });
}

        public async Task AssignProjectAsync(int empId, int projectId)
{
    await ExecuteAsync(async () =>
    {
        var employeeProject = new EmployeeProject { EmpId = empId, ProjectId = projectId };
        await _employeeProjectsRepository.AddAsync(employeeProject);
    });
}

        public async Task ApiTestAsync()
{
    // Assuming logger is an instance of ILogger<ApiTestAsync>
    SafeExecute(async () =>
    {
        // 1. Create Department
        logger.LogInformation("Creating department: IT, Location = New York");
        try
        {
            await _departmentsRepository.AddAsync(new Department { DeptName = "IT", Location = "New York" });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating department IT");
        }

        // 1b. Create Second Department
        logger.LogInformation("Creating department: HR, Location = London");
        try
        {
            await _departmentsRepository.AddAsync(new Department { DeptName = "HR", Location = "London" });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating department HR");
        }

        // 2. Create Project in Dept 1
        logger.LogInformation("Creating project: Project Alpha, DeptId = 1");
        try
        {
            await _projectsRepository.AddAsync(new Project { ProjectName = "Project Alpha", DeptId = 1 });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating project Alpha");
        }

        // 3. Create Employee
        logger.LogInformation("Creating employee: John Doe, Salary = 75000, DeptId = 1");
        try
        {
            await _employeesRepository.AddAsync(new Employee { Name = "John Doe", Salary = 75000, DepartmentId = 1 });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating employee John Doe");
        }

        // 3b. Create Second Employee
        logger.LogInformation("Creating employee: Jane Smith, Salary = 80000, DeptId = 2");
        try
        {
            await _employeesRepository.AddAsync(new Employee { Name = "Jane Smith", Salary = 80000, DepartmentId = 2 });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating employee Jane Smith");
        }

        // 4. Assign Employee to Project
        logger.LogInformation("Assigning employee 1 to project 1");
        try
        {
            await _employeeProjectsRepository.AddAsync(new EmployeeProject { EmpId = 1, ProjectId = 1 });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error assigning employee 1 to project 1");
        }

        // 5. Read Employee
        logger.LogInformation("Reading employee ID 1");
        try
        {
            var employee = await _employeesRepository.GetByIdAsync(1);
            if (employee != null)
            {
                logger.LogInformation($"Employee 1: Name = {employee.Name}, Salary = {employee.Salary}, Dept = {employee.DepartmentId}");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error reading employee 1");
        }

        // 6. Update Employee
        logger.LogInformation("Updating employee ID 2: Name = Jane S. Smith, DeptId = 1");
        try
        {
            var employee = await _employeesRepository.GetByIdAsync(2);
            if (employee != null)
            {
                employee.Name = "Jane S. Smith";
                employee.DepartmentId = 1;
                await _employeesRepository.UpdateAsync(employee);
                logger.LogInformation("Employee 2 updated successfully");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating employee 2");
        }

        // 7. Give Raise
        logger.LogInformation("Giving raise to employee ID 1: Amount = 5000, User = postman_admin");
        try
        {
            var employee = await _employeesRepository.GetByIdAsync(1);
            if (employee != null)
            {
                employee.Salary += 5000;
                await _employeesRepository.UpdateAsync(employee);
                await _auditLogRepository.AddAsync(new AuditLog
                {
                    EmpId = 1,
                    Action = "Raise",
                    Details = "Raise of 5000 applied",
                    LogDate = DateTime.Now,
                    LogUser = "postman_admin"
                });
                logger.LogInformation("Raise applied successfully for employee 1");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error giving raise to employee 1");
        }

        // 8. Read Department
        logger.LogInformation("Reading department ID 1");
        try
        {
            var department = await _departmentsRepository.GetByIdAsync(1);
            if (department != null)
            {
                logger.LogInformation($"Department 1: Name = {department.DeptName}, Location = {department.Location}");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error reading department 1");
        }

        // 9. Update Department
        logger.LogInformation("Updating department ID 2: Name = Human Resources, Location = Paris");
        try
        {
            var department = await _departmentsRepository.GetByIdAsync(2);
            if (department != null)
            {
                department.DeptName = "Human Resources";
                department.Location = "Paris";
                await _departmentsRepository.UpdateAsync(department);
                logger.LogInformation("Department 2 updated successfully");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating department 2");
        }

        // 10. Read Project
        logger.LogInformation("Reading project ID 1");
        try
        {
            var project = await _projectsRepository.GetByIdAsync(1);
            if (project != null)
            {
                logger.LogInformation($"Project 1: Name = {project.ProjectName}, Dept = {project.DeptId}");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error reading project 1");
        }

        // 11. Update Project
        logger.LogInformation("Updating project ID 1: Name = Project Beta, DeptId = 2");
        try
        {
            var project = await _projectsRepository.GetByIdAsync(1);
            if (project != null)
            {
                project.ProjectName = "Project Beta";
                project.DeptId = 2;
                await _projectsRepository.UpdateAsync(project);
                logger.LogInformation("Project 1 updated successfully");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating project 1");
        }

        // 12. Update Department Salary
        logger.LogInformation("Updating dept 1 salary by 10%");
        try
        {
            var employees = await _employeesRepository.GetAllAsync();
            foreach (var emp in employees)
            {
                if (emp.DepartmentId == 1)
                {
                    emp.Salary *= 1.10m;
                    await _employeesRepository.UpdateAsync(emp);
                }
            }
            logger.LogInformation("Dept 1 salaries updated successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating dept 1 salaries");
        }

        // 13. Get Department Count
        logger.LogInformation("Getting employee count in Dept 1");
        try
        {
            var employees = await _employeesRepository.GetAllAsync();
            var count = employees.Count(e => e.DepartmentId == 1);
            logger.LogInformation($"Employee count in Dept 1: {count}");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting employee count in Dept 1");
        }

        // 14. Calculate Bonus
        logger.LogInformation("Calculating bonus for employee 1");
        try
        {
            var employee = await _employeesRepository.GetByIdAsync(1);
            if (employee != null)
            {
                var bonus = employee.Salary * 0.10m; // Assuming 10% bonus
                logger.LogInformation($"Calculated bonus for employee 1: {bonus}");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error calculating bonus for employee 1");
        }

        // 15. Get Total Salary
        logger.LogInformation("Getting total salary in Dept 1");
        try
        {
            var employees = await _employeesRepository.GetAllAsync();
            var totalSalary = employees.Where(e => e.DepartmentId == 1).Sum(e => e.Salary);
            logger.LogInformation($"Total salary in Dept 1: {totalSalary}");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting total salary in Dept 1");
        }

        // 16. Get Project Count
        logger.LogInformation("Getting project count in Dept 2");
        try
        {
            var projects = await _projectsRepository.GetAllAsync();
            var count = projects.Count(p => p.DeptId == 2);
            logger.LogInformation($"Project count in Dept 2: {count}");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting project count in Dept 2");
        }

        // 17. Remove Employee from Project
        logger.LogInformation("Removing employee 1 from project 1");
        try
        {
            await _employeeProjectsRepository.DeleteAsync(1, 1);
            logger.LogInformation("Removal successful");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error removing employee 1 from project 1");
        }

        // 18. Delete Project
        logger.LogInformation("Deleting project ID 1");
        try
        {
            await _projectsRepository.DeleteAsync(1);
            logger.LogInformation("Project 1 deleted successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting project 1");
        }

        // 19. Delete Employee
        logger.LogInformation("Deleting employee ID 2");
        try
        {
            await _employeesRepository.DeleteAsync(2);
            logger.LogInformation("Employee 2 deleted successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting employee 2");
        }

        // 20. Delete Department
        logger.LogInformation("Deleting department ID 2");
        try
        {
            var employees = await _employeesRepository.GetAllAsync();
            if (!employees.Any(e => e.DepartmentId == 2))
            {
                await _departmentsRepository.DeleteAsync(2);
                logger.LogInformation("Department 2 deleted successfully");
            }
            else
            {
                logger.LogWarning("Cannot delete department 2 with existing employees");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting department 2");
        }

        // Verify results
        logger.LogInformation("Final state of departments table:");
        var departments = await _departmentsRepository.GetAllAsync();
        foreach (var dept in departments)
        {
            logger.LogInformation($"ID: {dept.DeptId}, Name: {dept.DeptName}, Location: {dept.Location}");
        }

        logger.LogInformation("Final state of employees table:");
        var allEmployees = await _employeesRepository.GetAllAsync();
        foreach (var emp in allEmployees)
        {
            logger.LogInformation($"ID: {emp.EmpId}, Name: {emp.Name}, Salary: {emp.Salary}, Dept: {emp.DepartmentId}");
        }

        logger.LogInformation("Final state of projects table:");
        var allProjects = await _projectsRepository.GetAllAsync();
        foreach (var proj in allProjects)
        {
            logger.LogInformation($"ID: {proj.ProjectId}, Name: {proj.ProjectName}, Dept: {proj.DeptId}");
        }

        logger.LogInformation("Final state of employee_projects table:");
        var employeeProjects = await _employeeProjectsRepository.GetAllAsync();
        foreach (var empProj in employeeProjects)
        {
            logger.LogInformation($"Emp ID: {empProj.EmpId}, Project ID: {empProj.ProjectId}");
        }

        logger.LogInformation("Final state of audit_log table:");
        var auditLogs = await _auditLogRepository.GetAllAsync();
        foreach (var log in auditLogs)
        {
            logger.LogInformation($"Log ID: {log.LogId}, Emp ID: {log.EmpId}, Dept ID: {log.DeptId}, Proj ID: {log.ProjectId}, Action: {log.Action}, Details: {log.Details}, User: {log.LogUser}, Date: {log.LogDate}");
        }
    }, logger, "ApiTestAsync");
}
    }
}