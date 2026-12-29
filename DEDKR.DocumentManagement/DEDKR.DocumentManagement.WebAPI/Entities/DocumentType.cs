namespace DEDKR.DocumentManagement.WebAPI.Entities
{
    public class DocumentType
    {
        public long Id { get; set; }

        public long DocumentCategoryId { get; set; }

        public long? ParentDocumentTypeId { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }
    }
}
