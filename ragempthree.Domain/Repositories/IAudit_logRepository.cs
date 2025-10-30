using System.Collections.Generic;
using System.Threading.Tasks;
using ragempthree.Domain.Entities;

namespace ragempthree.Domain.Repositories
{
    public interface IAudit_logRepository
    {
        Task<AuditLog> GetByIdAsync(int logId);
        Task<IEnumerable<AuditLog>> GetAllAsync();
        Task AddAsync(AuditLog auditLog);
        Task UpdateAsync(AuditLog auditLog);
        Task DeleteAsync(int logId);
    }
}