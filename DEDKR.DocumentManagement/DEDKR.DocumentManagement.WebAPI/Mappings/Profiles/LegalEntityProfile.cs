using AutoMapper;
using DEDKR.DocumentManagement.WebAPI.DTOs.Document;
using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Mappings.Profiles
{
    public class LegalEntityProfile : Profile
    {
        public LegalEntityProfile()
        {
            CreateMap<LegalEntityCreateDTO, LegalEntity>()
                .ForMember(
                    dest => dest.Id,
                    opt => opt.Ignore())

                .ForMember(
                    dest => dest.FullName,
                    opt => opt.MapFrom(src => src.full_name))

                .ForMember(
                    dest => dest.Tin,
                    opt => opt.MapFrom(src => src.tin))

                .ForMember(
                    dest => dest.Address,
                    opt => opt.MapFrom(src => src.address));
        }
    }
}
