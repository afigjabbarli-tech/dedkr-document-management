using DEDKR.DocumentManagement.WebAPI.Common.Entities.Implementations;

namespace DEDKR.DocumentManagement.WebAPI.Entities
{
    public class PropertyType : BaseEntity<Guid, DateTime>
    {
        public Guid? ParentUid { get; set; }

        // General information
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public int DisplayOrder { get; set; }

        // Navigation properties
        public PropertyType? Parent { get; set; }
        public ICollection<PropertyType> Children { get; set; } = [];
    }
}
