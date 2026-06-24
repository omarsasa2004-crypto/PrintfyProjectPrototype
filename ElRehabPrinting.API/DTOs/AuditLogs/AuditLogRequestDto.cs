namespace ElRehabPrinting.API.DTOs.AuditLogs
{
    public class AuditLogRequestDto
    {
        public int? ActorId { get; set; }
        public string ActorRole { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string EntityType { get; set; } = string.Empty;
        public int EntityId { get; set; }
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public string? IpAddress { get; set; }
    }
}
