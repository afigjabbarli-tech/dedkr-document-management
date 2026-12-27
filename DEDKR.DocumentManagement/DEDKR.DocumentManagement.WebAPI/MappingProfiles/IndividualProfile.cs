using AutoMapper;
using DEDKR.DocumentManagement.WebAPI.DTOs.Individual;
using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.MappingProfiles
{
    public class IndividualProfile : Profile
    {
        public IndividualProfile()
        {
            CreateMap<Individual, IndividualDetailDTO>()
               .ForMember(
                   dest => dest.person_id,
                   opt => opt.MapFrom(src => src.PersonId))
               .ForMember(
                   dest => dest.first_name,
                   opt => opt.MapFrom(src => src.FirstName))
               .ForMember(
                   dest => dest.last_name,
                   opt => opt.MapFrom(src => src.LastName))
               .ForMember(
                   dest => dest.patronymic,
                   opt => opt.MapFrom(src => src.Patronymic))
               .ForMember(
                   dest => dest.birth_date,
                   opt => opt.MapFrom(src => src.BirthDate))
               .ForMember(
                   dest => dest.fin,
                   opt => opt.MapFrom(src => src.Fin))
               .ForMember(
                   dest => dest.identity_card_type_id,
                   opt => opt.MapFrom(src => src.IdentityCardTypeId))
               .ForMember(
                   dest => dest.identity_card_type_name,
                   opt => opt.MapFrom(src => src.IdentityCardType!.Name))
               .ForMember(
                   dest => dest.identity_card_series_and_number,
                   opt => opt.MapFrom(src => src.IdentityCardSeriesAndNumber))
               .ForMember(
                   dest => dest.address,
                   opt => opt.MapFrom(src => src.Address));
        }
    }
}
