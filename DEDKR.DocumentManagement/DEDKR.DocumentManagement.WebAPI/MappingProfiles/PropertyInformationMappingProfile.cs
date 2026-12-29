using AutoMapper;
using DEDKR.DocumentManagement.WebAPI.DTOs.Document;
using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Mappings.Profiles
{
    public sealed class PropertyInformationMappingProfile : Profile
    {
        public PropertyInformationMappingProfile()
        {
            CreateMap<PropertyDetailCreateDTO, PropertyInformation>()

                .ForMember(
                    dest => dest.Id,
                    opt => opt.Ignore())

                .ForMember(
                    dest => dest.DocumentId,
                    opt => opt.Ignore())

                .ForMember(
                    dest => dest.PropertyNumber,
                    opt => opt.MapFrom(src => src.property_number))

                .ForMember(
                    dest => dest.PropertyTypeId,
                    opt => opt.MapFrom(src => src.property_type_id))

                .ForMember(
                    dest => dest.TerritorialUnitId,
                    opt => opt.MapFrom(src => src.territorial_unit_id))

                .ForMember(
                    dest => dest.StreetId,
                    opt => opt.MapFrom(src => src.street_or_avenue_id));
        }
    }
}