namespace DEDKR.DocumentManagement.WebAPI.Entities
{
    public class DocumentType
    {
        public long Id { get; set; }
        public long? ParentId { get; set; }
        public string? Name { get; set; }
    }
}
