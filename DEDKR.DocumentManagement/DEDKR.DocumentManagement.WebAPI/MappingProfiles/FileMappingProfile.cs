using AutoMapper;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Models.File;

namespace DEDKR.DocumentManagement.WebAPI.MappingProfiles
{
    public class FileMappingProfile : Profile
    {
        public FileMappingProfile()
        {
            CreateMap<FileUploadResult, FileMetadata>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.StorageProvider, o => o.Ignore())
                .ForMember(d => d.FileCategory, o => o.Ignore())
                .ForMember(d => d.FileFormat, o => o.Ignore());
        }
    }
}
