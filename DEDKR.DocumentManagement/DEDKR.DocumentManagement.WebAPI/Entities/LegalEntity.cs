namespace DEDKR.DocumentManagement.WebAPI.Entities
{
    public class LegalEntity
    {
        public long PersonId { get; set; }

        public long PersonTypeId { get; set; }

        public string? Name { get; set; }

        public string? Tin { get; set; }

        public string? Address { get; set; }
    }
}
