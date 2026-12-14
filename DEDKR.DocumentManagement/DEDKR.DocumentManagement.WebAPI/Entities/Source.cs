using DEDKR.DocumentManagement.WebAPI.Common.Entities.Implementations;

namespace DEDKR.DocumentManagement.WebAPI.Entities
{
    public class Source : BaseEntity<Guid, DateTime>
    {
        // Foreign key
        public Guid SourceCategoryUid { get; set; }

        // General information
        public string Name { get; set; } = null!;
        public string? ShortName { get; set; }
        public string? Abbreviation { get; set; }
        public string? Description { get; set; }

        // Activity period
        public DateTime? ActivityStartDate { get; set; }
        public DateTime? ActivityEndDate { get; set; }
        public string? ActivityPeriodNote { get; set; }

        // Navigation properties
        public SourceCategory SourceCategory { get; set; } = null!;
    }
}
