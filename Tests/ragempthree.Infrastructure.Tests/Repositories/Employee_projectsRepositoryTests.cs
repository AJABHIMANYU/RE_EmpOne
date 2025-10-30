using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ragempthree.Domain.Entities;
using ragempthree.Infrastructure;
using ragempthree.Infrastructure.Repositories;
using Xunit;

namespace ragempthree.Infrastructure.Tests.Repositories
{
    /// <summary>
    /// Unit tests for the Employee_projectsRepository using an in-memory SQLite database.
    /// </summary>
    public class Employee_projectsRepositoryTests
    {
        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsCorrectEntity()
        {
            using (var connection = new SqliteConnection("DataSource=:memory:"))
            {
                await connection.OpenAsync();

                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    await context.Database.EnsureCreatedAsync();

                    // Seed data
                    var employee = new Employee { EmpId = 1, Name = "John Doe", Salary = 50000, DepartmentId = 1 };
                    var project = new Project { ProjectId = 1, ProjectName = "Project A", DeptId = 1 };
                    await context.Employees.AddAsync(employee);
                    await context.Projects.AddAsync(project);
                    await context.SaveChangesAsync();

                    var employeeProject = new EmployeeProject { EmpId = 1, ProjectId = 1 };
                    await context.EmployeeProjects.AddAsync(employeeProject);
                    await context.SaveChangesAsync();

                    var repository = new Employee_projectsRepository(context);

                    // Act
                    var result = await repository.GetByIdAsync(1, 1);

                    // Assert
                    Assert.NotNull(result);
                    Assert.Equal(1, result.EmpId);
                    Assert.Equal(1, result.ProjectId);
                }
            }
        }

        [Fact]
        public async Task GetByIdAsync_NonExistentId_ReturnsNull()
        {
            using (var connection = new SqliteConnection("DataSource=:memory:"))
            {
                await connection.OpenAsync();

                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    await context.Database.EnsureCreatedAsync();

                    var repository = new Employee_projectsRepository(context);

                    // Act
                    var result = await repository.GetByIdAsync(999, 999);

                    // Assert
                    Assert.Null(result);
                }
            }
        }

        [Fact]
        public async Task GetAllAsync_MultipleEntities_ReturnsAllEntities()
        {
            using (var connection = new SqliteConnection("DataSource=:memory:"))
            {
                await connection.OpenAsync();

                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    await context.Database.EnsureCreatedAsync();

                    // Seed data
                    var employee1 = new Employee { EmpId = 1, Name = "John Doe", Salary = 50000, DepartmentId = 1 };
                    var employee2 = new Employee { EmpId = 2, Name = "Jane Smith", Salary = 60000, DepartmentId = 1 };
                    var project1 = new Project { ProjectId = 1, ProjectName = "Project A", DeptId = 1 };
                    var project2 = new Project { ProjectId = 2, ProjectName = "Project B", DeptId = 1 };
                    await context.Employees.AddRangeAsync(employee1, employee2);
                    await context.Projects.AddRangeAsync(project1, project2);
                    await context.SaveChangesAsync();

                    var employeeProject1 = new EmployeeProject { EmpId = 1, ProjectId = 1 };
                    var employeeProject2 = new EmployeeProject { EmpId = 2, ProjectId = 2 };
                    await context.EmployeeProjects.AddRangeAsync(employeeProject1, employeeProject2);
                    await context.SaveChangesAsync();

                    var repository = new Employee_projectsRepository(context);

                    // Act
                    var result = await repository.GetAllAsync();

                    // Assert
                    Assert.Equal(2, result.Count());
                }
            }
        }

        [Fact]
        public async Task GetAllAsync_EmptyDatabase_ReturnsEmptyCollection()
        {
            using (var connection = new SqliteConnection("DataSource=:memory:"))
            {
                await connection.OpenAsync();

                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    await context.Database.EnsureCreatedAsync();

                    var repository = new Employee_projectsRepository(context);

                    // Act
                    var result = await repository.GetAllAsync();

                    // Assert
                    Assert.Empty(result);
                }
            }
        }

        [Fact]
        public async Task AddAsync_ValidEntity_PersistsSuccessfully()
        {
            using (var connection = new SqliteConnection("DataSource=:memory:"))
            {
                await connection.OpenAsync();

                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    await context.Database.EnsureCreatedAsync();

                    // Seed data
                    var employee = new Employee { EmpId = 1, Name = "John Doe", Salary = 50000, DepartmentId = 1 };
                    var project = new Project { ProjectId = 1, ProjectName = "Project A", DeptId = 1 };
                    await context.Employees.AddAsync(employee);
                    await context.Projects.AddAsync(project);
                    await context.SaveChangesAsync();

                    var repository = new Employee_projectsRepository(context);

                    var employeeProject = new EmployeeProject { EmpId = 1, ProjectId = 1 };

                    // Act
                    await repository.AddAsync(employeeProject);

                    // Assert
                    var result = await context.EmployeeProjects.FindAsync(1, 1);
                    Assert.NotNull(result);
                    Assert.Equal(1, result.EmpId);
                    Assert.Equal(1, result.ProjectId);
                }
            }
        }

        [Fact]
        public async Task UpdateAsync_ExistingEntity_ChangesPersist()
        {
            using (var connection = new SqliteConnection("DataSource=:memory:"))
            {
                await connection.OpenAsync();

                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    await context.Database.EnsureCreatedAsync();

                    // Seed data
                    var employee = new Employee { EmpId = 1, Name = "John Doe", Salary = 50000, DepartmentId = 1 };
                    var project = new Project { ProjectId = 1, ProjectName = "Project A", DeptId = 1 };
                    await context.Employees.AddAsync(employee);
                    await context.Projects.AddAsync(project);
                    await context.SaveChangesAsync();

                    var employeeProject = new EmployeeProject { EmpId = 1, ProjectId = 1 };
                    await context.EmployeeProjects.AddAsync(employeeProject);
                    await context.SaveChangesAsync();

                    var repository = new Employee_projectsRepository(context);

                    // Act
                    employeeProject.ProjectId = 2;
                    await repository.UpdateAsync(employeeProject);

                    // Assert
                    var result = await context.EmployeeProjects.FindAsync(1, 2);
                    Assert.NotNull(result);
                    Assert.Equal(1, result.EmpId);
                    Assert.Equal(2, result.ProjectId);
                }
            }
        }

        [Fact]
        public async Task DeleteAsync_ExistingEntity_RemovedFromDatabase()
        {
            using (var connection = new SqliteConnection("DataSource=:memory:"))
            {
                await connection.OpenAsync();

                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    await context.Database.EnsureCreatedAsync();

                    // Seed data
                    var employee = new Employee { EmpId = 1, Name = "John Doe", Salary = 50000, DepartmentId = 1 };
                    var project = new Project { ProjectId = 1, ProjectName = "Project A", DeptId = 1 };
                    await context.Employees.AddAsync(employee);
                    await context.Projects.AddAsync(project);
                    await context.SaveChangesAsync();

                    var employeeProject = new EmployeeProject { EmpId = 1, ProjectId = 1 };
                    await context.EmployeeProjects.AddAsync(employeeProject);
                    await context.SaveChangesAsync();

                    var repository = new Employee_projectsRepository(context);

                    // Act
                    await repository.DeleteAsync(1, 1);

                    // Assert
                    var result = await context.EmployeeProjects.FindAsync(1, 1);
                    Assert.Null(result);
                }
            }
        }

        [Fact]
        public async Task DeleteAsync_NonExistentEntity_NoExceptionThrown()
        {
            using (var connection = new SqliteConnection("DataSource=:memory:"))
            {
                await connection.OpenAsync();

                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    await context.Database.EnsureCreatedAsync();

                    var repository = new Employee_projectsRepository(context);

                    // Act & Assert
                    await repository.DeleteAsync(999, 999);
                    // No exception should be thrown
                }
            }
        }
    }
}
