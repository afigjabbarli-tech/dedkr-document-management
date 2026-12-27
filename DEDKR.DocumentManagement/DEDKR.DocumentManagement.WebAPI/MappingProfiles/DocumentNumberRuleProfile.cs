using AutoMapper;
using DEDKR.DocumentManagement.WebAPI.DTOs.DocumentType;
using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.MappingProfiles
{
    public class DocumentNumberRuleProfile : Profile
    {
        public DocumentNumberRuleProfile()
        {
            CreateMap<DocumentNumberRule, DocumentNumberRuleDTO>()
                .ForMember(
                    dest => dest.number_label,
                    opt => opt.MapFrom(src => src.NumberLabel))
                .ForMember(
                    dest => dest.is_required,
                    opt => opt.MapFrom(src => src.IsRequired))
                .ForMember(
                    dest => dest.exact_length,
                    opt => opt.MapFrom(src => src.ExactLength));
        }
    }
}
