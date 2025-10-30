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
    /// Unit tests for the ProjectsRepository class, ensuring correct CRUD operations.
    /// </summary>
    public class ProjectsRepositoryTests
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

                var project = new Project { ProjectId = 1, ProjectName = "Project Alpha", DeptId = 1 };
                await context.Projects.AddAsync(project);
                await context.SaveChangesAsync();

                var repository = new ProjectsRepository(context);

                var result = await repository.GetByIdAsync(1);

                Assert.NotNull(result);
                Assert.Equal(1, result.ProjectId);
                Assert.Equal("Project Alpha", result.ProjectName);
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

                var repository = new ProjectsRepository(context);

                var result = await repository.GetByIdAsync(999);

                Assert.Null(result);
            }
        }

        [Fact]
        public async Task GetAllAsync_MultipleEntities_ReturnsAll()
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

                var projects = new List<Project>
                {
                    new Project { ProjectId = 1, ProjectName = "Project Alpha", DeptId = 1 },
                    new Project { ProjectId = 2, ProjectName = "Project Beta", DeptId = 1 }
                };
                await context.Projects.AddRangeAsync(projects);
                await context.SaveChangesAsync();

                var repository = new ProjectsRepository(context);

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

                var repository = new ProjectsRepository(context);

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

                var project = new Project { ProjectId = 1, ProjectName = "Project Alpha", DeptId = 1 };

                var repository = new ProjectsRepository(context);
                await repository.AddAsync(project);

                var result = await context.Projects.FindAsync(1);

                Assert.NotNull(result);
                Assert.Equal("Project Alpha", result.ProjectName);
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

                var project = new Project { ProjectId = 1, ProjectName = "Project Alpha", DeptId = 1 };
                await context.Projects.AddAsync(project);
                await context.SaveChangesAsync();

                project.ProjectName = "Project Alpha Updated";

                var repository = new ProjectsRepository(context);
                await repository.UpdateAsync(project);

                var result = await context.Projects.FindAsync(1);

                Assert.NotNull(result);
                Assert.Equal("Project Alpha Updated", result.ProjectName);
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

                var project = new Project { ProjectId = 1, ProjectName = "Project Alpha", DeptId = 1 };
                await context.Projects.AddAsync(project);
                await context.SaveChangesAsync();

                var repository = new ProjectsRepository(context);
                await repository.DeleteAsync(1);

                var result = await context.Projects.FindAsync(1);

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

                var repository = new ProjectsRepository(context);

                // This should not throw an exception
                await repository.DeleteAsync(999);
            }
        }
    }
}
