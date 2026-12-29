using AutoMapper;
using DEDKR.DocumentManagement.WebAPI.DTOs.Document;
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

            CreateMap<IndividualCreateDTO, Individual>()

                .ForMember(
                    dest => dest.PersonId,
                    opt => opt.Ignore())

                .ForMember(
                    dest => dest.PersonTypeId,
                    opt => opt.Ignore())

                .ForMember(
                    dest => dest.FirstName,
                    opt => opt.MapFrom(src => src.first_name))

                .ForMember(
                    dest => dest.LastName,
                    opt => opt.MapFrom(src => src.last_name))

                .ForMember(
                    dest => dest.Patronymic,
                    opt => opt.MapFrom(src => src.patronymic))

                .ForMember(
                    dest => dest.BirthDate,
                    opt => opt.MapFrom(src => src.birth_date))

                .ForMember(
                    dest => dest.Fin,
                    opt => opt.MapFrom(src => src.fin))

                .ForMember(
                    dest => dest.IdentityCardTypeId,
                    opt => opt.MapFrom(src => src.identity_card_type_id))

                .ForMember(
                    dest => dest.IdentityCardSeriesAndNumber,
                    opt => opt.MapFrom(src => src.identity_card_series_and_number))

                .ForMember(
                    dest => dest.Address,
                    opt => opt.MapFrom(src => src.address))

                .ForMember(
                    dest => dest.IdentityCardType,
                    opt => opt.Ignore());
        }
    }
}
