using ElRehabPrinting.API.Data;
using ElRehabPrinting.API.Models;
using ElRehabPrinting.API.Repostitories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ElRehabPrinting.API.Repostitories.Implementations
{
    public class AuditLogRepository : GenericRepository<AuditLog>, IAuditLogRepository
    {
        public AuditLogRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<AuditLog>> GetByActorAsync(int actorId)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(a=>a.Actor_User_Id==actorId)
                .ToListAsync();
        }

        public async Task<IEnumerable<AuditLog>> GetByEntityAsync(string entityType, int entityId)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(a=>a.Entity_Type==entityType && a.Entity_Id==entityId)
                .ToListAsync();
        }

        public async Task<IEnumerable<AuditLog>> GetRecentLogsAsync(int count)
        {
            return await _dbSet
                .AsNoTracking()
                .OrderByDescending(a=> a.Created_At)
                .Take(count)
                .ToListAsync();
        }

        public async Task<AuditLog?> GetWithActorAsync(long logId)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(a=>a.Actor)
                .FirstOrDefaultAsync(a=>a.Id==logId);
        }
    }
}
