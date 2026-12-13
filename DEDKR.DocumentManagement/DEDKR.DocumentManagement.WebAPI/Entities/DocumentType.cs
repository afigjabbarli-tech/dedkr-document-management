using DEDKR.DocumentManagement.WebAPI.Common.Entities.Implementations;

namespace DEDKR.DocumentManagement.WebAPI.Entities
{
    public class DocumentType : BaseEntity<Guid, DateTime>
    {
        public Guid? ParentUid { get; set; }

        public string Name { get; set; } = null!;
        public string? Description { get; set; }

        public int DisplayOrder { get; set; }


        public DocumentType? Parent { get; set; }

        public ICollection<DocumentType> Children { get; set; } = [];
        // Many to many elaqesi qurulur...
        public ICollection<DocumentTypeStorageInstitution> StorageInstitutions
        { get; set; } = [];
    }
}
