using DEDKR.DocumentManagement.WebAPI.Common.Entities.Implementations;

namespace DEDKR.DocumentManagement.WebAPI.Entities
{
    public class StorageInstitution : BaseEntity<Guid, DateTime>
    {
        public string Name { get; set; } = null!;
        public string? ShortName { get; set; }
        public string? Abbreviation { get; set; }
        public string? Description { get; set; }

        // Contact information
        public string? Address { get; set; }
        public string? PostalCode { get; set; }
        public string? PhoneNumber { get; set; }
        public string? FaxNumber { get; set; }
        public string? Email { get; set; }
        public string? WebsiteUrl { get; set; }

        // Activity information
        public DateTime? ActivityStartDate { get; set; }
        public DateTime? ActivityEndDate { get; set; }
        public string? ActivityPeriodNote { get; set; }

        // Many to many elaqesi qurulur...
        public ICollection<DocumentTypeStorageInstitution> DocumentTypes
        { get; set; } = [];
    }
}
