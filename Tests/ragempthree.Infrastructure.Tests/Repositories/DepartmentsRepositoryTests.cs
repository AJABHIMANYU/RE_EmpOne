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
    /// Unit tests for the DepartmentsRepository using an in-memory SQLite database.
    /// </summary>
    public class DepartmentsRepositoryTests
    {
        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsDepartment()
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

                    var department = new Department { DeptId = 1, DeptName = "HR", Location = "Building A" };
                    await context.Departments.AddAsync(department);
                    await context.SaveChangesAsync();

                    var repository = new DepartmentsRepository(context);

                    var result = await repository.GetByIdAsync(1);

                    Assert.NotNull(result);
                    Assert.Equal("HR", result.DeptName);
                    Assert.Equal("Building A", result.Location);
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

                    var repository = new DepartmentsRepository(context);

                    var result = await repository.GetByIdAsync(999);

                    Assert.Null(result);
                }
            }
        }

        [Fact]
        public async Task GetAllAsync_MultipleEntities_ReturnsAllDepartments()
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

                    var departments = new List<Department>
                    {
                        new Department { DeptId = 1, DeptName = "HR", Location = "Building A" },
                        new Department { DeptId = 2, DeptName = "IT", Location = "Building B" }
                    };

                    await context.Departments.AddRangeAsync(departments);
                    await context.SaveChangesAsync();

                    var repository = new DepartmentsRepository(context);

                    var result = await repository.GetAllAsync();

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

                    var repository = new DepartmentsRepository(context);

                    var result = await repository.GetAllAsync();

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

                    var repository = new DepartmentsRepository(context);

                    var department = new Department { DeptId = 1, DeptName = "Finance", Location = "Building C" };
                    await repository.AddAsync(department);

                    var result = await context.Departments.FindAsync(1);

                    Assert.NotNull(result);
                    Assert.Equal("Finance", result.DeptName);
                    Assert.Equal("Building C", result.Location);
                }
            }
        }

        [Fact]
        public async Task UpdateAsync_ExistingEntity_UpdatesSuccessfully()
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

                    var department = new Department { DeptId = 1, DeptName = "Marketing", Location = "Building D" };
                    await context.Departments.AddAsync(department);
                    await context.SaveChangesAsync();

                    var repository = new DepartmentsRepository(context);

                    department.DeptName = "Sales";
                    await repository.UpdateAsync(department);

                    var result = await context.Departments.FindAsync(1);

                    Assert.NotNull(result);
                    Assert.Equal("Sales", result.DeptName);
                }
            }
        }

        [Fact]
        public async Task UpdateAsync_NonExistentEntity_NoChanges()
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

                    var repository = new DepartmentsRepository(context);

                    var department = new Department { DeptId = 999, DeptName = "NonExistent", Location = "Nowhere" };
                    await repository.UpdateAsync(department);

                    var result = await context.Departments.FindAsync(999);

                    Assert.Null(result);
                }
            }
        }

        [Fact]
        public async Task DeleteAsync_ExistingEntity_RemovesSuccessfully()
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

                    var department = new Department { DeptId = 1, DeptName = "Operations", Location = "Building E" };
                    await context.Departments.AddAsync(department);
                    await context.SaveChangesAsync();

                    var repository = new DepartmentsRepository(context);

                    await repository.DeleteAsync(1);

                    var result = await context.Departments.FindAsync(1);

                    Assert.Null(result);
                }
            }
        }

        [Fact]
        public async Task DeleteAsync_NonExistentEntity_NoChanges()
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

                    var repository = new DepartmentsRepository(context);

                    await repository.DeleteAsync(999);

                    var result = await context.Departments.FindAsync(999);

                    Assert.Null(result);
                }
            }
        }
    }
}
