using ElRehabPrinting.API.Models;

namespace ElRehabPrinting.API.Repostitories.Interfaces
{
    public interface IAuditLogRepository:IGenericRepository<AuditLog>
    {
        Task<IEnumerable<AuditLog>> GetByActorAsync(int actorId);
        Task<IEnumerable<AuditLog>> GetByEntityAsync(string entityType, int entityId);
        Task<IEnumerable<AuditLog>> GetRecentLogsAsync(int count);
        Task<AuditLog?> GetWithActorAsync(long logId);
    }
}
