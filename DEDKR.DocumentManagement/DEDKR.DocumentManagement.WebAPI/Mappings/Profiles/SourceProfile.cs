using AutoMapper;
using DEDKR.DocumentManagement.WebAPI.DTOs.Source;
using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Mappings.Profiles
{
    public class SourceProfile : Profile
    {
        public SourceProfile()
        {
            // Create mapping
            CreateMap<SourceCreateDTO, Source>()
                .ForMember(dest => dest.SourceCategoryUid,
                    opt => opt.MapFrom(src => src.source_category_uid))
                .ForMember(dest => dest.Name,
                    opt => opt.MapFrom(src => src.name))
                .ForMember(dest => dest.ShortName,
                    opt => opt.MapFrom(src => src.short_name))
                .ForMember(dest => dest.Abbreviation,
                    opt => opt.MapFrom(src => src.abbreviation))
                .ForMember(dest => dest.Description,
                    opt => opt.MapFrom(src => src.description))
                .ForMember(dest => dest.ActivityStartDate,
                    opt => opt.MapFrom(src => src.activity_start_date))
                .ForMember(dest => dest.ActivityEndDate,
                    opt => opt.MapFrom(src => src.activity_end_date))
                .ForMember(dest => dest.ActivityPeriodNote,
                    opt => opt.MapFrom(src => src.activity_period_note))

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
                .ForMember(dest => dest.SourceCategory,
                    opt => opt.Ignore());


            // Update mapping
            CreateMap<SourceUpdateDTO, Source>()
                .ForMember(dest => dest.SourceCategoryUid,
                    opt => opt.MapFrom(src => src.source_category_uid))
                .ForMember(dest => dest.Name,
                    opt => opt.MapFrom(src => src.name))
                .ForMember(dest => dest.ShortName,
                    opt => opt.MapFrom(src => src.short_name))
                .ForMember(dest => dest.Abbreviation,
                    opt => opt.MapFrom(src => src.abbreviation))
                .ForMember(dest => dest.Description,
                    opt => opt.MapFrom(src => src.description))
                .ForMember(dest => dest.ActivityStartDate,
                    opt => opt.MapFrom(src => src.activity_start_date))
                .ForMember(dest => dest.ActivityEndDate,
                    opt => opt.MapFrom(src => src.activity_end_date))
                .ForMember(dest => dest.ActivityPeriodNote,
                    opt => opt.MapFrom(src => src.activity_period_note))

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
                .ForMember(dest => dest.SourceCategory,
                    opt => opt.Ignore());


            // Detail mapping
            CreateMap<Source, SourceDetailDTO>()

                // General information
                .ForMember(dest => dest.name,
                    opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.short_name,
                    opt => opt.MapFrom(src => src.ShortName))
                .ForMember(dest => dest.abbreviation,
                    opt => opt.MapFrom(src => src.Abbreviation))
                .ForMember(dest => dest.description,
                    opt => opt.MapFrom(src => src.Description))

                // Activity period
                .ForMember(dest => dest.activity_start_date,
                    opt => opt.MapFrom(src => src.ActivityStartDate))
                .ForMember(dest => dest.activity_end_date,
                    opt => opt.MapFrom(src => src.ActivityEndDate))
                .ForMember(dest => dest.activity_period_note,
                    opt => opt.MapFrom(src => src.ActivityPeriodNote))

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
            CreateMap<Source, SourceSummaryDTO>()
                .ForMember(dest => dest.uid,
                    opt => opt.MapFrom(src => src.Uid))

                // General information
                .ForMember(dest => dest.name,
                    opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.short_name,
                    opt => opt.MapFrom(src => src.ShortName))
                .ForMember(dest => dest.abbreviation,
                    opt => opt.MapFrom(src => src.Abbreviation))

                // Activity period
                .ForMember(dest => dest.activity_start_date,
                    opt => opt.MapFrom(src => src.ActivityStartDate))
                .ForMember(dest => dest.activity_end_date,
                    opt => opt.MapFrom(src => src.ActivityEndDate))
                .ForMember(dest => dest.activity_period_note,
                    opt => opt.MapFrom(src => src.ActivityPeriodNote));


            // Option mapping
            CreateMap<Source, SourceOptionDTO>()
                .ForMember(dest => dest.uid,
                    opt => opt.MapFrom(src => src.Uid))
                .ForMember(dest => dest.name,
                    opt => opt.MapFrom(src => src.Name));
        }
    }
}
