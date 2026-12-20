namespace DEDKR.DocumentManagement.WebAPI.Entities
{
    public class Individual
    {
        public long Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string? Patronymic { get; set; }
        public string? IdentityDocumentSerialNumber { get; set; }
        public string? Address { get; set; }
        public string? Fin { get; set; }
    }
}
