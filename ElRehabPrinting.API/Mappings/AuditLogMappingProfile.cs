using AutoMapper;
using ElRehabPrinting.API.DTOs.AuditLogs;
using ElRehabPrinting.API.Models;

namespace ElRehabPrinting.API.Mappings
{
    public class AuditLogMappingProfile : Profile
    {
        public AuditLogMappingProfile()
        {
            // INSERT-ONLY — no inbound mapping
            // ── AuditLog → AuditLogResponseDto ───────────────────────────
            CreateMap<AuditLog, AuditLogResponseDto>()
                .ForMember(d => d.ActorName,   o => o.MapFrom(s =>
                    s.Actor != null ? s.Actor.Name : "System"))
                .ForMember(d => d.ActorRole,   o => o.MapFrom(s =>
                    s.Actor != null ? s.Actor.Role : "System"))
                .ForMember(d => d.Action,      o => o.MapFrom(s => s.Action))
                .ForMember(d => d.EntityType,  o => o.MapFrom(s => s.Entity_Type))
                .ForMember(d => d.EntityId,    o => o.MapFrom(s => s.Entity_Id))
                .ForMember(d => d.OldValue,    o => o.MapFrom(s => s.Old_Value))
                .ForMember(d => d.NewValue,    o => o.MapFrom(s => s.New_Value))
                .ForMember(d => d.IpAddress,   o => o.MapFrom(s => s.Ip_Address))
                .ForMember(d => d.CreatedAt,   o => o.MapFrom(s => s.Created_At));
        }
    }
}
