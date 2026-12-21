using AutoMapper;
using DEDKR.DocumentManagement.WebAPI.DTOs.Document;
using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Mappings.Profiles
{
    public class PropertyDetailProfile : Profile
    {
        public PropertyDetailProfile()
        {
            CreateMap<PropertyDetailCreateDTO, PropertyDetail>()
                .ForMember(
                    dest => dest.Id,
                    opt => opt.Ignore())

                .ForMember(
                    dest => dest.DocumentId,
                    opt => opt.Ignore())

                .ForMember(
                    dest => dest.PropertyTypeId,
                    opt => opt.MapFrom(src => src.property_type_id))

                .ForMember(
                    dest => dest.TerritorialUnitId,
                    opt => opt.MapFrom(src => src.territorial_unit_id))

                .ForMember(
                    dest => dest.StreetOrAvenue,
                    opt => opt.MapFrom(src => src.street_or_avenue))

                .ForMember(
                    dest => dest.PropertyNumber,
                    opt => opt.MapFrom(src => src.property_number));
        }
    }
}
