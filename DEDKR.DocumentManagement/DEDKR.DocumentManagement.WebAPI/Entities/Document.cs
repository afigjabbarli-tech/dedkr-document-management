namespace DEDKR.DocumentManagement.WebAPI.Entities
{
    public class Document
    {
        public string Name { get; set; } = null!;
        public string? DocumentNumber { get; set; }
        public DateTime? DocumentDate { get; set; }
        public string? IssuingInstitutionName { get; set; }
        public string? SignatoryName { get; set; }
    }
}
