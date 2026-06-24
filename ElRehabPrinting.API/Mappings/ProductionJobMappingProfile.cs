using AutoMapper;
using ElRehabPrinting.API.DTOs.ProductionJobs;
using ElRehabPrinting.API.Models;

namespace ElRehabPrinting.API.Mappings
{
    public class ProductionJobMappingProfile:Profile
    {
        public ProductionJobMappingProfile() 
        {

            CreateMap<CreateProductionJobDto, ProductionJob>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Production_Status, o => o.Ignore())
                .ForMember(d => d.Started_At, o => o.Ignore())
                .ForMember(d => d.Finished_At, o => o.Ignore())
                .ForMember(d => d.Updated_At, o => o.Ignore())
                .ForMember(d => d.Created_By_Supervisor_Id, o => o.Ignore())
                .ForMember(d => d.Created_At, o => o.Ignore());

            CreateMap<ProductionJob, ProductionJobResponseDto>()
                 .ForMember(d => d.Status, o => o.MapFrom(s => s.Production_Status))
                 .ForMember(d => d.OrderId, o => o.MapFrom(s => s.Order_Id))
                 .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Order.Product.Name))
                 .ForMember(d => d.AssignedWorkerName, o => o.MapFrom(s =>
                 s.AssignedWorker != null ? s.AssignedWorker.Name : "Unassigned"))
                 .ForMember(d => d.SupervisorName, o => o.MapFrom(s => s.CreatedBySupervisor.Name))
                 .ForMember(d => d.StartedAt, o => o.MapFrom(s => s.Started_At))
                 .ForMember(d => d.FinishedAt, o => o.MapFrom(s => s.Finished_At));

            CreateMap<ProductionJob, ProductionJobSummaryDto>()
    .ForMember(d => d.OrderId, o => o.MapFrom(s => s.Order_Id))
    .ForMember(d => d.Status, o => o.MapFrom(s => s.Production_Status))
    .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Order.Product.Name))
    .ForMember(d => d.AssignedWorkerName, o => o.MapFrom(s => s.AssignedWorker != null ? s.AssignedWorker.Name : null))
    .ForMember(d => d.EstimatedCompletion, o => o.MapFrom(s => s.Estimated_Completion));


        }
    }
}
