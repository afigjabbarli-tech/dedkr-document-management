using DEDKR.DocumentManagement.WebAPI.Common.Entities.Implementations;

namespace DEDKR.DocumentManagement.WebAPI.Entities
{
    public class SourceCategory : BaseEntity<Guid, DateTime>
    {
        public Guid? ParentUid { get; set; }

        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public int DisplayOrder { get; set; }

        // Navigation properties
        public SourceCategory? Parent { get; set; }

        public ICollection<SourceCategory> Children
        { get; set; } = [];

        public ICollection<Source> Sources
        { get; set; } = [];
    }
}
