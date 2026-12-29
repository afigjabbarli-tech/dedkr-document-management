using AutoMapper;
using DEDKR.DocumentManagement.WebAPI.DTOs.Document;
using DEDKR.DocumentManagement.WebAPI.DTOs.LegalEntity;
using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.MappingProfiles
{
    public class LegalEntityProfile : Profile
    {
        public LegalEntityProfile() 
        {
            CreateMap<LegalEntity, LegalEntityDetailDTO>()
                .ForMember(
                    dest => dest.person_id,
                    opt => opt.MapFrom(src => src.PersonId))
                .ForMember(
                    dest => dest.name,
                    opt => opt.MapFrom(src => src.Name))
                .ForMember(
                    dest => dest.tin,
                    opt => opt.MapFrom(src => src.Tin))
                .ForMember(
                    dest => dest.address,
                    opt => opt.MapFrom(src => src.Address));

            CreateMap<LegalEntityCreateDTO, LegalEntity>()
                .ForMember(
                    dest => dest.PersonId,
                    opt => opt.Ignore())
                .ForMember(
                    dest => dest.PersonTypeId,
                    opt => opt.Ignore())
                .ForMember(
                    dest => dest.Name,
                    opt => opt.MapFrom(src => src.name))
                .ForMember(
                    dest => dest.Tin,
                    opt => opt.MapFrom(src => src.tin))
                .ForMember(
                    dest => dest.Address,
                    opt => opt.MapFrom(src => src.address));
        }
    }
}
