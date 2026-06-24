using ElRehabPrinting.API.DTOs.AuditLogs;

namespace ElRehabPrinting.API.Services.Interfaces
{
    public interface IAuditLogService
    {
        Task LogAsync(int? actorId, string actorRole, string action,
                      string entityType, int entityId,
                      string? oldValue = null, string? newValue = null,
                      string? ipAddress = null);

        Task<IEnumerable<AuditLogResponseDto>> GetByActorAsync(int actorId);
        Task<IEnumerable<AuditLogResponseDto>> GetByEntityAsync(string entityType, int entityId);
        Task<IEnumerable<AuditLogResponseDto>> GetRecentAsync(int count);
    }
}