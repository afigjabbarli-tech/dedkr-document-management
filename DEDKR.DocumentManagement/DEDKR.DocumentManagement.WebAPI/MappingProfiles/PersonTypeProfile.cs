using AutoMapper;
using DEDKR.DocumentManagement.WebAPI.DTOs.PersonType;
using DEDKR.DocumentManagement.WebAPI.DTOs.PropertyType;
using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.MappingProfiles
{
    public class PersonTypeProfile : Profile
    {
        public PersonTypeProfile()
        {
            CreateMap<PropertyType, PropertyTypeOptionDTO>()
                .ForMember(
                    dest => dest.value,
                    opt => opt.MapFrom(src => src.Id))
                .ForMember(
                    dest => dest.label,
                    opt => opt.MapFrom(src => src.Name));
        }
    }
}
