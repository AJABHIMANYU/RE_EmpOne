using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ragempthree.Domain.Entities;
using ragempthree.Domain.Repositories;
using ragempthree.Infrastructure;

namespace ragempthree.Infrastructure.Repositories
{
    public class Audit_logRepository : IAudit_logRepository
    {
        private readonly ApplicationDbContext _context;

        public Audit_logRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<AuditLog> GetByIdAsync(int logId)
        {
            return await _context.AuditLogs.FindAsync(logId);
        }

        public async Task<IEnumerable<AuditLog>> GetAllAsync()
        {
            return await _context.AuditLogs.ToListAsync();
        }

        public async Task AddAsync(AuditLog auditLog)
        {
            await _context.AuditLogs.AddAsync(auditLog);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(AuditLog auditLog)
        {
            _context.AuditLogs.Update(auditLog);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int logId)
        {
            var auditLog = await GetByIdAsync(logId);
            if (auditLog != null)
            {
                _context.AuditLogs.Remove(auditLog);
                await _context.SaveChangesAsync();
            }
        }
    }
}