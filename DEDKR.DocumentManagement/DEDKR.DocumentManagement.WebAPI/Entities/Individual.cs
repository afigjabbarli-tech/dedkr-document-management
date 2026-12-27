namespace DEDKR.DocumentManagement.WebAPI.Entities
{
    public class Individual
    {
        public long PersonId { get; set; }

        public long PersonTypeId { get; set; }

        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public string? Patronymic { get; set; }

        public DateTime? BirthDate { get; set; }

        public string? Fin { get; set; }

        public long IdentityCardTypeId { get; set; }

        public string? IdentityCardSeriesAndNumber { get; set; }

        public string? Address { get; set; }

        // Navigation property
        public IdentityCardType? IdentityCardType { get; set; }
    }
}
