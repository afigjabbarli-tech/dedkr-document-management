using AutoMapper;
using DEDKR.DocumentManagement.WebAPI.DTOs.PropertyType;
using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.MappingProfiles
{
    public class PropertyTypeFieldRuleProfile : Profile
    {
        public PropertyTypeFieldRuleProfile()
        {
            CreateMap<PropertyTypeFieldRule, PropertyTypeFieldRuleDTO>()
                .ForMember(
                    dest => dest.field_key,
                    opt => opt.MapFrom(src => src.FieldKey))
                .ForMember(
                    dest => dest.label,
                    opt => opt.MapFrom(src => src.Label))
                .ForMember(
                    dest => dest.is_visible,
                    opt => opt.MapFrom(src => src.IsVisible))
                .ForMember(
                    dest => dest.is_required,
                    opt => opt.MapFrom(src => src.IsRequired))
                .ForMember(
                    dest => dest.sort_order,
                    opt => opt.MapFrom(src => src.SortOrder));
        }
    }
}
