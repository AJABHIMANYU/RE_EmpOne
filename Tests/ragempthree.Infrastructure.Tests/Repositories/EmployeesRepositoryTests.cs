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
    /// Unit tests for the EmployeesRepository class, ensuring correct CRUD operations.
    /// </summary>
    public class EmployeesRepositoryTests
    {
        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsCorrectEntity()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();

                var department = new Department { DeptId = 1, DeptName = "HR", Location = "Building A" };
                await context.Departments.AddAsync(department);
                await context.SaveChangesAsync();

                var employee = new Employee { EmpId = 1, Name = "John Doe", Salary = 50000, DepartmentId = 1 };
                await context.Employees.AddAsync(employee);
                await context.SaveChangesAsync();

                var repository = new EmployeesRepository(context);

                var result = await repository.GetByIdAsync(1);

                Assert.NotNull(result);
                Assert.Equal(1, result.EmpId);
                Assert.Equal("John Doe", result.Name);
            }
        }

        [Fact]
        public async Task GetByIdAsync_NonExistentId_ReturnsNull()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();

                var repository = new EmployeesRepository(context);

                var result = await repository.GetByIdAsync(999);

                Assert.Null(result);
            }
        }

        [Fact]
        public async Task GetAllAsync_MultipleEntities_ReturnsAllEntities()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();

                var department = new Department { DeptId = 1, DeptName = "HR", Location = "Building A" };
                await context.Departments.AddAsync(department);
                await context.SaveChangesAsync();

                var employees = new List<Employee>
                {
                    new Employee { EmpId = 1, Name = "John Doe", Salary = 50000, DepartmentId = 1 },
                    new Employee { EmpId = 2, Name = "Jane Smith", Salary = 60000, DepartmentId = 1 }
                };
                await context.Employees.AddRangeAsync(employees);
                await context.SaveChangesAsync();

                var repository = new EmployeesRepository(context);

                var result = await repository.GetAllAsync();

                Assert.Equal(2, result.Count());
            }
        }

        [Fact]
        public async Task GetAllAsync_EmptyDatabase_ReturnsEmptyCollection()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();

                var repository = new EmployeesRepository(context);

                var result = await repository.GetAllAsync();

                Assert.Empty(result);
            }
        }

        [Fact]
        public async Task AddAsync_ValidEntity_PersistsSuccessfully()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();

                var department = new Department { DeptId = 1, DeptName = "HR", Location = "Building A" };
                await context.Departments.AddAsync(department);
                await context.SaveChangesAsync();

                var employee = new Employee { EmpId = 1, Name = "John Doe", Salary = 50000, DepartmentId = 1 };

                var repository = new EmployeesRepository(context);
                await repository.AddAsync(employee);

                var result = await context.Employees.FindAsync(1);

                Assert.NotNull(result);
                Assert.Equal("John Doe", result.Name);
            }
        }

        [Fact]
        public async Task UpdateAsync_ExistingEntity_ChangesPersist()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();

                var department = new Department { DeptId = 1, DeptName = "HR", Location = "Building A" };
                await context.Departments.AddAsync(department);
                await context.SaveChangesAsync();

                var employee = new Employee { EmpId = 1, Name = "John Doe", Salary = 50000, DepartmentId = 1 };
                await context.Employees.AddAsync(employee);
                await context.SaveChangesAsync();

                employee.Name = "John Updated";

                var repository = new EmployeesRepository(context);
                await repository.UpdateAsync(employee);

                var result = await context.Employees.FindAsync(1);

                Assert.NotNull(result);
                Assert.Equal("John Updated", result.Name);
            }
        }

        [Fact]
        public async Task UpdateAsync_NonExistentEntity_NoChangesPersist()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();

                var employee = new Employee { EmpId = 999, Name = "Non Existent", Salary = 50000, DepartmentId = 1 };

                var repository = new EmployeesRepository(context);
                await repository.UpdateAsync(employee);

                var result = await context.Employees.FindAsync(999);

                Assert.Null(result);
            }
        }

        [Fact]
        public async Task DeleteAsync_ExistingEntity_RemovedFromDatabase()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();

                var department = new Department { DeptId = 1, DeptName = "HR", Location = "Building A" };
                await context.Departments.AddAsync(department);
                await context.SaveChangesAsync();

                var employee = new Employee { EmpId = 1, Name = "John Doe", Salary = 50000, DepartmentId = 1 };
                await context.Employees.AddAsync(employee);
                await context.SaveChangesAsync();

                var repository = new EmployeesRepository(context);
                await repository.DeleteAsync(1);

                var result = await context.Employees.FindAsync(1);

                Assert.Null(result);
            }
        }

        [Fact]
        public async Task DeleteAsync_NonExistentEntity_NoExceptionThrown()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();

                var repository = new EmployeesRepository(context);
                await repository.DeleteAsync(999);

                // No exception should be thrown, and the test should pass.
            }
        }
    }
}
