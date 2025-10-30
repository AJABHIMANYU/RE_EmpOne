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
    /// Unit tests for the Audit_logRepository class, ensuring correct CRUD operations.
    /// </summary>
    public class Audit_logRepositoryTests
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

                    var auditLog = new AuditLog
                    {
                        LogId = 1,
                        EmpId = 1,
                        DeptId = 1,
                        ProjectId = 1,
                        Action = "Create",
                        Details = "Created a new record",
                        LogDate = DateTime.UtcNow,
                        LogUser = "testuser"
                    };

                    await context.AuditLogs.AddAsync(auditLog);
                    await context.SaveChangesAsync();

                    var repository = new Audit_logRepository(context);

                    var result = await repository.GetByIdAsync(1);

                    Assert.NotNull(result);
                    Assert.Equal(1, result.LogId);
                    Assert.Equal("Create", result.Action);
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

                    var repository = new Audit_logRepository(context);

                    var result = await repository.GetByIdAsync(999);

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

                    var auditLogs = new List<AuditLog>
                    {
                        new AuditLog { LogId = 1, EmpId = 1, DeptId = 1, ProjectId = 1, Action = "Create", Details = "Created a new record", LogDate = DateTime.UtcNow, LogUser = "testuser1" },
                        new AuditLog { LogId = 2, EmpId = 2, DeptId = 2, ProjectId = 2, Action = "Update", Details = "Updated a record", LogDate = DateTime.UtcNow, LogUser = "testuser2" }
                    };

                    await context.AuditLogs.AddRangeAsync(auditLogs);
                    await context.SaveChangesAsync();

                    var repository = new Audit_logRepository(context);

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

                    var repository = new Audit_logRepository(context);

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

                    var auditLog = new AuditLog
                    {
                        LogId = 1,
                        EmpId = 1,
                        DeptId = 1,
                        ProjectId = 1,
                        Action = "Create",
                        Details = "Created a new record",
                        LogDate = DateTime.UtcNow,
                        LogUser = "testuser"
                    };

                    var repository = new Audit_logRepository(context);

                    await repository.AddAsync(auditLog);

                    var result = await context.AuditLogs.FindAsync(1);

                    Assert.NotNull(result);
                    Assert.Equal("Create", result.Action);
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

                    var auditLog = new AuditLog
                    {
                        LogId = 1,
                        EmpId = 1,
                        DeptId = 1,
                        ProjectId = 1,
                        Action = "Create",
                        Details = "Created a new record",
                        LogDate = DateTime.UtcNow,
                        LogUser = "testuser"
                    };

                    await context.AuditLogs.AddAsync(auditLog);
                    await context.SaveChangesAsync();

                    var repository = new Audit_logRepository(context);

                    auditLog.Action = "Update";
                    await repository.UpdateAsync(auditLog);

                    var result = await context.AuditLogs.FindAsync(1);

                    Assert.NotNull(result);
                    Assert.Equal("Update", result.Action);
                }
            }
        }

        [Fact]
        public async Task UpdateAsync_NonExistentEntity_NoChangesPersist()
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

                    var auditLog = new AuditLog
                    {
                        LogId = 999,
                        EmpId = 1,
                        DeptId = 1,
                        ProjectId = 1,
                        Action = "Update",
                        Details = "Updated a non-existent record",
                        LogDate = DateTime.UtcNow,
                        LogUser = "testuser"
                    };

                    var repository = new Audit_logRepository(context);

                    await repository.UpdateAsync(auditLog);

                    var result = await context.AuditLogs.FindAsync(999);

                    Assert.Null(result);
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

                    var auditLog = new AuditLog
                    {
                        LogId = 1,
                        EmpId = 1,
                        DeptId = 1,
                        ProjectId = 1,
                        Action = "Create",
                        Details = "Created a new record",
                        LogDate = DateTime.UtcNow,
                        LogUser = "testuser"
                    };

                    await context.AuditLogs.AddAsync(auditLog);
                    await context.SaveChangesAsync();

                    var repository = new Audit_logRepository(context);

                    await repository.DeleteAsync(1);

                    var result = await context.AuditLogs.FindAsync(1);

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

                    var repository = new Audit_logRepository(context);

                    await repository.DeleteAsync(999);

                    // No exception should be thrown, and the test should pass.
                }
            }
        }
    }
}
