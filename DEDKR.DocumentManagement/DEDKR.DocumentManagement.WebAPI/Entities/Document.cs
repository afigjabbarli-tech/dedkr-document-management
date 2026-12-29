namespace DEDKR.DocumentManagement.WebAPI.Entities
{
    public class Document
    {
        public long Id { get; set; }
        public long DocumentTypeId { get; set; }
        public DateTime? DocumentDate { get; set; }
        public string? DocumentNumber { get; set; }
    }
}
