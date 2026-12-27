using AutoMapper;
using DEDKR.DocumentManagement.WebAPI.DTOs.PersonType;
using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.MappingProfiles
{
    public class PersonTypeProfile : Profile
    {
        public PersonTypeProfile()
        {
            CreateMap<PersonType, PersonTypeOptionDTO>()
                .ForMember(
                    dest => dest.value,
                    opt => opt.MapFrom(src => src.PersonTypeId))
                .ForMember(
                    dest => dest.label,
                    opt => opt.MapFrom(src => src.Name));
        }
    }
}
