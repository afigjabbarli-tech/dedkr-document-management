namespace DEDKR.DocumentManagement.WebAPI.Entities
{
    public class LegalEntity
    {
        public long Id { get; set; }
        public string? FullName { get; set; }
        public string? Tin { get; set; }
        public string? Address { get; set; }
    }
}
