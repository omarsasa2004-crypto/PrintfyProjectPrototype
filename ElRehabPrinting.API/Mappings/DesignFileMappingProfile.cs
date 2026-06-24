using AutoMapper;
using ElRehabPrinting.API.DTOs.DesignFiles;
using ElRehabPrinting.API.Models;

namespace ElRehabPrinting.API.Mappings
{
    public class DesignFileMappingProfile : Profile
    {
        public DesignFileMappingProfile()
        {
            CreateMap<DesignFile, DesignFileResponseDto>()
                 .ForMember(d => d.OriginalFileName, o => o.MapFrom(s => s.Original_FileName))
                 .ForMember(d => d.FileSizeBytes, o => o.MapFrom(s => s.File_Size_Bytes))
                 .ForMember(d => d.UploadedAt, o => o.MapFrom(s => s.Uploaded_At))
                 .ForMember(d => d.UploadedByName, o => o.MapFrom(s => s.Uploaded_By != null ?
                s.Uploaded_By.Name : null));


        }
    }
}
