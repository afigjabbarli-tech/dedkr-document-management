using AutoMapper;
using DEDKR.DocumentManagement.WebAPI.DTOs.Document;
using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Mappings.Profiles
{
    public class PropertyTechnicalDetailProfile : Profile
    {
        public PropertyTechnicalDetailProfile()
        {
            CreateMap<PropertyTechnicalDetailCreateDTO, PropertyTechnicalDetail>()
                .ForMember(
                    dest => dest.Id,
                    opt => opt.Ignore())

                .ForMember(
                    dest => dest.PropertyDetailId,
                    opt => opt.Ignore())

                .ForMember(
                    dest => dest.TotalArea,
                    opt => opt.MapFrom(src => src.total_area))

                .ForMember(
                    dest => dest.LivingArea,
                    opt => opt.MapFrom(src => src.living_area))

                .ForMember(
                    dest => dest.MainArea,
                    opt => opt.MapFrom(src => src.main_area))

                .ForMember(
                    dest => dest.AuxiliaryArea,
                    opt => opt.MapFrom(src => src.auxiliary_area))

                .ForMember(
                    dest => dest.RoomCount,
                    opt => opt.MapFrom(src => src.room_count))

                .ForMember(
                    dest => dest.LandArea,
                    opt => opt.MapFrom(src => src.land_area))

                .ForMember(
                    dest => dest.FloorNumber,
                    opt => opt.MapFrom(src => src.floor_number))

                .ForMember(
                    dest => dest.Entrance,
                    opt => opt.MapFrom(src => src.entrance));
        }
    }
}
