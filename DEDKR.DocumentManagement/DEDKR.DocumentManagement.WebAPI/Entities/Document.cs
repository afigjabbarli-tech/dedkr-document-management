namespace DEDKR.DocumentManagement.WebAPI.Entities
{
    public class Document
    {
        public long Id { get; set; }
        public long DocumentTypeId { get; set; }
        public string DocumentName { get; set; } = null!;
        public string? IssuingAuthorityName { get; set; }
        public DateTime DocumentDate { get; set; }
        public string DocumentNumber { get; set; } = null!;
        public string? SignatoryName { get; set; }
    }
}
