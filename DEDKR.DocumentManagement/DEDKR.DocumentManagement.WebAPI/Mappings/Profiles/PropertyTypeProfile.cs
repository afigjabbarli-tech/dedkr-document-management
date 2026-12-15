using AutoMapper;
using DEDKR.DocumentManagement.WebAPI.DTOs.PropertyType;
using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Mappings.Profiles
{
    public class PropertyTypeProfile : Profile
    {
        public PropertyTypeProfile()
        {
            CreateMap<PropertyTypeCreateDTO, PropertyType>()
                // General information
                .ForMember(dest => dest.ParentUid,
                    opt => opt.MapFrom(src => src.parent_uid))
                .ForMember(dest => dest.Name,
                    opt => opt.MapFrom(src => src.name))
                .ForMember(dest => dest.Description,
                    opt => opt.MapFrom(src => src.description))
                .ForMember(dest => dest.DisplayOrder,
                    opt => opt.MapFrom(src => src.display_order))

                // Identity
                .ForMember(dest => dest.Uid, opt => opt.Ignore())

                // Audit information
                .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())

                // Soft delete information
                .ForMember(dest => dest.DeletedBy, opt => opt.Ignore())
                .ForMember(dest => dest.DeletedAt, opt => opt.Ignore())
                .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())

                // Navigation properties
                .ForMember(dest => dest.Parent, opt => opt.Ignore())
                .ForMember(dest => dest.Children, opt => opt.Ignore());


            CreateMap<PropertyType, PropertyTypeDetailDTO>()
                // General information
                .ForMember(dest => dest.name,
                    opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.description,
                    opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.display_order,
                    opt => opt.MapFrom(src => src.DisplayOrder))

                // Audit information
                .ForMember(dest => dest.created_by,
                    opt => opt.MapFrom(src => src.CreatedBy))
                .ForMember(dest => dest.created_at,
                    opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.updated_by,
                    opt => opt.MapFrom(src => src.UpdatedBy))
                .ForMember(dest => dest.updated_at,
                    opt => opt.MapFrom(src => src.UpdatedAt));

            CreateMap<PropertyType, PropertyTypeSummaryDTO>()
                .ForMember(dest => dest.uid,
                    opt => opt.MapFrom(src => src.Uid))
                .ForMember(dest => dest.name,
                    opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.description,
                    opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.display_order,
                    opt => opt.MapFrom(src => src.DisplayOrder));

            CreateMap<PropertyType, PropertyTypeOptionDTO>()
                .ForMember(dest => dest.uid,
                    opt => opt.MapFrom(src => src.Uid))
                .ForMember(dest => dest.name,
                    opt => opt.MapFrom(src => src.Name));

            CreateMap<PropertyTypeUpdateDTO, PropertyType>()
                // General information
                .ForMember(dest => dest.ParentUid,
                    opt => opt.MapFrom(src => src.parent_uid))
                .ForMember(dest => dest.Name,
                    opt => opt.MapFrom(src => src.name))
                .ForMember(dest => dest.Description,
                    opt => opt.MapFrom(src => src.description))
                .ForMember(dest => dest.DisplayOrder,
                    opt => opt.MapFrom(src => src.display_order))

                // Identity
                .ForMember(dest => dest.Uid, opt => opt.Ignore())

                // Audit information
                .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())

                // Soft delete information
                .ForMember(dest => dest.DeletedBy, opt => opt.Ignore())
                .ForMember(dest => dest.DeletedAt, opt => opt.Ignore())
                .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())

                // Navigation properties
                .ForMember(dest => dest.Parent, opt => opt.Ignore())
                .ForMember(dest => dest.Children, opt => opt.Ignore());
        }
    }
}
