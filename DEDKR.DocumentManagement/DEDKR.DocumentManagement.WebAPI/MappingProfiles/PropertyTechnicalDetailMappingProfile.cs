using AutoMapper;
using DEDKR.DocumentManagement.WebAPI.DTOs.Document;
using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Mappings.Profiles
{
    public sealed class PropertyTechnicalDetailMappingProfile : Profile
    {
        public PropertyTechnicalDetailMappingProfile()
        {
            CreateMap<PropertyTechnicalDetailCreateDTO, PropertyTechnicalDetail>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.PropertyInformationId, o => o.Ignore())
                .ForMember(d => d.TotalArea, o => o.MapFrom(s => s.total_area))
                .ForMember(d => d.LivingArea, o => o.MapFrom(s => s.living_area))
                .ForMember(d => d.MainArea, o => o.MapFrom(s => s.main_area))
                .ForMember(d => d.AuxiliaryArea, o => o.MapFrom(s => s.auxiliary_area))
                .ForMember(d => d.RoomCount, o => o.MapFrom(s => s.room_count))
                .ForMember(d => d.LandArea, o => o.MapFrom(s => s.land_area))
                .ForMember(d => d.PropertyCount, o => o.MapFrom(s => s.property_count));
        }
    }
}