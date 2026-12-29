using AutoMapper;
using DEDKR.DocumentManagement.WebAPI.DTOs.Document;
using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Mappings.Profiles
{
    public class DocumentMappingProfile : Profile
    {
        public DocumentMappingProfile()
        {
            CreateMap<DocumentCreateDTO, Document>()
                .ForMember(
                    dest => dest.Id,
                    opt => opt.Ignore())
                .ForMember(
                    dest => dest.DocumentTypeId,
                    opt => opt.MapFrom(src => src.document_type_id))
                .ForMember(
                    dest => dest.DocumentDate,
                    opt => opt.MapFrom(src => src.document_date))
                .ForMember(
                    dest => dest.DocumentNumber,
                    opt => opt.MapFrom(src => src.document_number));
        }
    }
}