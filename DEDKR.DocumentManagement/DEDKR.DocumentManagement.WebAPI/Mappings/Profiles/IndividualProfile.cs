using AutoMapper;
using DEDKR.DocumentManagement.WebAPI.DTOs.Document;
using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Mappings.Profiles
{
    public class IndividualProfile : Profile
    {
        public IndividualProfile()
        {
            CreateMap<IndividualCreateDTO, Individual>()
                .ForMember(
                    dest => dest.Id,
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
                    dest => dest.Fin,
                    opt => opt.MapFrom(src => src.fin))

                .ForMember(
                    dest => dest.IdentityDocumentSerialNumber,
                    opt => opt.MapFrom(
                        src => src.identity_document_serial_number))

                .ForMember(
                    dest => dest.Address,
                    opt => opt.MapFrom(src => src.address));
        }
    }
}
