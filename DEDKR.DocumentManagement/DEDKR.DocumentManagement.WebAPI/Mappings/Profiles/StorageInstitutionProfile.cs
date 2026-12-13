using AutoMapper;
using DEDKR.DocumentManagement.WebAPI.DTOs.StorageInstitution;
using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Mappings.Profiles
{
    public class StorageInstitutionProfile : Profile
    {
        public StorageInstitutionProfile()
        {
            // StorageInstitutionCreateDTO -> StorageInstitution
            CreateMap<StorageInstitutionCreateDTO, StorageInstitution>()

                // Primary key
                .ForMember(d => d.Uid, o => o.Ignore())

                // General information
                .ForMember(d => d.Name, o => o.MapFrom(s => s.name))
                .ForMember(d => d.ShortName, o => o.MapFrom(s => s.short_name))
                .ForMember(d => d.Abbreviation, o => o.MapFrom(s => s.abbreviation))
                .ForMember(d => d.Description, o => o.MapFrom(s => s.description))

                // Contact information
                .ForMember(d => d.Address, o => o.MapFrom(s => s.address))
                .ForMember(d => d.PostalCode, o => o.MapFrom(s => s.postal_code))
                .ForMember(d => d.PhoneNumber, o => o.MapFrom(s => s.phone_number))
                .ForMember(d => d.FaxNumber, o => o.MapFrom(s => s.fax_number))
                .ForMember(d => d.Email, o => o.MapFrom(s => s.email))
                .ForMember(d => d.WebsiteUrl, o => o.MapFrom(s => s.website_url))

                // Activity information
                .ForMember(d => d.ActivityStartDate, o => o.MapFrom(s => s.activity_start_date))
                .ForMember(d => d.ActivityEndDate, o => o.MapFrom(s => s.activity_end_date))
                .ForMember(d => d.ActivityPeriodNote, o => o.MapFrom(s => s.activity_period_note))

                // Audit information
                .ForMember(d => d.CreatedBy, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedBy, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore())

                // Soft delete information
                .ForMember(d => d.DeletedBy, o => o.Ignore())
                .ForMember(d => d.DeletedAt, o => o.Ignore())
                .ForMember(d => d.IsDeleted, o => o.Ignore())

                // Navigation properties
                .ForMember(d => d.DocumentTypes, o => o.Ignore());


            // StorageInstitutionUpdateDTO -> StorageInstitution
            CreateMap<StorageInstitutionUpdateDTO, StorageInstitution>()

                // Primary key
                .ForMember(d => d.Uid, o => o.Ignore())

                // General information
                .ForMember(d => d.Name, o => o.MapFrom(s => s.name))
                .ForMember(d => d.ShortName, o => o.MapFrom(s => s.short_name))
                .ForMember(d => d.Abbreviation, o => o.MapFrom(s => s.abbreviation))
                .ForMember(d => d.Description, o => o.MapFrom(s => s.description))

                // Contact information
                .ForMember(d => d.Address, o => o.MapFrom(s => s.address))
                .ForMember(d => d.PostalCode, o => o.MapFrom(s => s.postal_code))
                .ForMember(d => d.PhoneNumber, o => o.MapFrom(s => s.phone_number))
                .ForMember(d => d.FaxNumber, o => o.MapFrom(s => s.fax_number))
                .ForMember(d => d.Email, o => o.MapFrom(s => s.email))
                .ForMember(d => d.WebsiteUrl, o => o.MapFrom(s => s.website_url))

                // Activity information
                .ForMember(d => d.ActivityStartDate, o => o.MapFrom(s => s.activity_start_date))
                .ForMember(d => d.ActivityEndDate, o => o.MapFrom(s => s.activity_end_date))
                .ForMember(d => d.ActivityPeriodNote, o => o.MapFrom(s => s.activity_period_note))

                // Audit information
                .ForMember(d => d.CreatedBy, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedBy, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore())

                // Soft delete information
                .ForMember(d => d.DeletedBy, o => o.Ignore())
                .ForMember(d => d.DeletedAt, o => o.Ignore())
                .ForMember(d => d.IsDeleted, o => o.Ignore())

                // Navigation properties
                .ForMember(d => d.DocumentTypes, o => o.Ignore());


            // StorageInstitution -> StorageInstitutionDetailDTO
            CreateMap<StorageInstitution, StorageInstitutionDetailDTO>()

                // General information
                .ForMember(d => d.name, o => o.MapFrom(s => s.Name))
                .ForMember(d => d.short_name, o => o.MapFrom(s => s.ShortName))
                .ForMember(d => d.abbreviation, o => o.MapFrom(s => s.Abbreviation))
                .ForMember(d => d.description, o => o.MapFrom(s => s.Description))

                // Contact information
                .ForMember(d => d.address, o => o.MapFrom(s => s.Address))
                .ForMember(d => d.postal_code, o => o.MapFrom(s => s.PostalCode))
                .ForMember(d => d.phone_number, o => o.MapFrom(s => s.PhoneNumber))
                .ForMember(d => d.fax_number, o => o.MapFrom(s => s.FaxNumber))
                .ForMember(d => d.email, o => o.MapFrom(s => s.Email))
                .ForMember(d => d.website_url, o => o.MapFrom(s => s.WebsiteUrl))

                // Activity information
                .ForMember(d => d.activity_start_date, o => o.MapFrom(s => s.ActivityStartDate))
                .ForMember(d => d.activity_end_date, o => o.MapFrom(s => s.ActivityEndDate))
                .ForMember(d => d.activity_period_note, o => o.MapFrom(s => s.ActivityPeriodNote))

                // Audit information
                .ForMember(d => d.created_by, o => o.MapFrom(s => s.CreatedBy))
                .ForMember(d => d.created_at, o => o.MapFrom(s => s.CreatedAt))
                .ForMember(d => d.updated_by, o => o.MapFrom(s => s.UpdatedBy))
                .ForMember(d => d.updated_at, o => o.MapFrom(s => s.UpdatedAt));

            // StorageInstitution -> StorageInstitutionSummaryDTO
            CreateMap<StorageInstitution, StorageInstitutionSummaryDTO>()

                //Primary key
                .ForMember(d => d.uid, o => o.MapFrom(s => s.Uid))

                // General information
                .ForMember(d => d.name, o => o.MapFrom(s => s.Name))
                .ForMember(d => d.short_name, o => o.MapFrom(s => s.ShortName))
                .ForMember(d => d.abbreviation, o => o.MapFrom(s => s.Abbreviation))

                // Contact information
                .ForMember(d => d.address, o => o.MapFrom(s => s.Address))
                .ForMember(d => d.phone_number, o => o.MapFrom(s => s.PhoneNumber))
                .ForMember(d => d.email, o => o.MapFrom(s => s.Email))

                // Activity information
                .ForMember(d => d.activity_start_date, o => o.MapFrom(s => s.ActivityStartDate))
                .ForMember(d => d.activity_end_date, o => o.MapFrom(s => s.ActivityEndDate));

            // StorageInstitution -> StorageInstitutionOptionDTO
            CreateMap<StorageInstitution, StorageInstitutionOptionDTO>()
                .ForMember(d => d.uid, o => o.MapFrom(s => s.Uid))
                .ForMember(d => d.name, o => o.MapFrom(s => s.Name));
        }
    }
}
