using AutoMapper;
using DEDKR.DocumentManagement.WebAPI.DTOs.SourceCategory;
using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Mappings.Profiles
{
    public class SourceCategoryProfile : Profile
    {
        public SourceCategoryProfile()
        {
            // Create mapping
            CreateMap<SourceCategoryCreateDTO, SourceCategory>()
                .ForMember(dest => dest.ParentUid,
                    opt => opt.MapFrom(src => src.parent_uid))
                .ForMember(dest => dest.Name,
                    opt => opt.MapFrom(src => src.name))
                .ForMember(dest => dest.Description,
                    opt => opt.MapFrom(src => src.description))
                .ForMember(dest => dest.DisplayOrder,
                    opt => opt.MapFrom(src => src.display_order))

                // Base entity properties
                .ForMember(dest => dest.Uid, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.DeletedBy, opt => opt.Ignore())
                .ForMember(dest => dest.DeletedAt, opt => opt.Ignore())
                .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())

                // Navigation properties
                .ForMember(dest => dest.Parent, opt => opt.Ignore())
                .ForMember(dest => dest.Children, opt => opt.Ignore());


            // Detail mapping
            CreateMap<SourceCategory, SourceCategoryDetailDTO>()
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

            // Summary mapping
            CreateMap<SourceCategory, SourceCategorySummaryDTO>()
                .ForMember(dest => dest.uid,
                    opt => opt.MapFrom(src => src.Uid))
                .ForMember(dest => dest.name,
                    opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.description,
                    opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.display_order,
                    opt => opt.MapFrom(src => src.DisplayOrder));

            // Option mapping
            CreateMap<SourceCategory, SourceCategoryOptionDTO>()
                .ForMember(dest => dest.uid,
                    opt => opt.MapFrom(src => src.Uid))
                .ForMember(dest => dest.name,
                    opt => opt.MapFrom(src => src.Name));

            // Update mapping
            CreateMap<SourceCategoryUpdateDTO, SourceCategory>()
                // General information
                .ForMember(dest => dest.ParentUid,
                    opt => opt.MapFrom(src => src.parent_uid))
                .ForMember(dest => dest.Name,
                    opt => opt.MapFrom(src => src.name))
                .ForMember(dest => dest.Description,
                    opt => opt.MapFrom(src => src.description))
                .ForMember(dest => dest.DisplayOrder,
                    opt => opt.MapFrom(src => src.display_order))

                // Base entity properties
                .ForMember(dest => dest.Uid, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.DeletedBy, opt => opt.Ignore())
                .ForMember(dest => dest.DeletedAt, opt => opt.Ignore())
                .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())

                // Navigation properties
                .ForMember(dest => dest.Parent, opt => opt.Ignore())
                .ForMember(dest => dest.Children, opt => opt.Ignore());
        }
    }
}
