using AutoMapper;
using ElRehabPrinting.API.Data;
using ElRehabPrinting.API.DTOs.AuditLogs;
using ElRehabPrinting.API.Models;
using ElRehabPrinting.API.Repostitories.Interfaces;
using ElRehabPrinting.API.Services.Interfaces;

namespace ElRehabPrinting.API.Services.Implementations
{
    public class AuditLogService : IAuditLogService
    {
        private readonly IAuditLogRepository _repo;
        private readonly IMapper _mapper;
        private readonly ILogger<AuditLogService> _logger;

        public AuditLogService(IAuditLogRepository repo, IMapper mapper,
             ILogger<AuditLogService> logger)
        {
            _repo = repo;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task LogAsync(int? actorId, string actorRole, string action,
            string entityType, int entityId,
            string? oldValue = null, string? newValue = null, string? ipAddress = null)
        {
            // Never throw — a logging failure must not kill the business operation
            try
            {
                var log = new AuditLog
                {
                    Actor_User_Id = actorId,
                    Action = action,
                    Actor_Role = actorRole,
                    Entity_Type = entityType,
                    Entity_Id = entityId,
                    Old_Value = oldValue,
                    New_Value = newValue,
                    Ip_Address = ipAddress,
                    Created_At = DateTime.UtcNow,
                };

                await _repo.AddAsync(log);
                await _repo.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "AuditLog write failed — Action: {Action}, Entity: {EntityType} #{EntityId}",
                    action, entityType, entityId);
            }
        }

        public async Task<IEnumerable<AuditLogResponseDto>> GetByActorAsync(int actorId)
        {
            var logs = await _repo.GetByActorAsync(actorId);
            return _mapper.Map<IEnumerable<AuditLogResponseDto>>(logs);
        }

        public async Task<IEnumerable<AuditLogResponseDto>> GetByEntityAsync(string entityType, int entityId)
        {
            var logs = await _repo.GetByEntityAsync(entityType, entityId);
            return _mapper.Map<IEnumerable<AuditLogResponseDto>>(logs);
        }

        public async Task<IEnumerable<AuditLogResponseDto>> GetRecentAsync(int count)
        {
            var logs = await _repo.GetRecentLogsAsync(count);
            return _mapper.Map<IEnumerable<AuditLogResponseDto>>(logs);
        }
    }
}