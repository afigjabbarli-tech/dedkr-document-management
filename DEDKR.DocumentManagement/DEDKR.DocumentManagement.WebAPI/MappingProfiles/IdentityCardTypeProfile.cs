using AutoMapper;
using DEDKR.DocumentManagement.WebAPI.DTOs.IdentityCardType;
using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.MappingProfiles
{
    public class IdentityCardTypeProfile : Profile
    {
        public IdentityCardTypeProfile()
        {
            CreateMap<IdentityCardType, IdentityCardTypeOptionDTO>()
                .ForMember(
                    dest => dest.value,
                    opt => opt.MapFrom(src => src.IdentityCardTypeId))
                .ForMember(
                    dest => dest.label,
                    opt => opt.MapFrom(src => src.Name));
        }
    }
}
