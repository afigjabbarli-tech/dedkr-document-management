namespace DEDKR.DocumentManagement.WebAPI.Entities
{
    public class PersonDetail
    {
        public long Id { get; set; }
        public long DocumentId { get; set; }
        public long PersonTypeId { get; set; }

        // Individual information
        public string? IndividualFirstName { get; set; }
        public string? IndividualLastName { get; set; }
        public string? IndividualPatronymic { get; set; }
        public string? IndividualFin { get; set; }
        public string? IndividualIdentityDocumentSerialNumber { get; set; }
        public string? IndividualAddress { get; set; }

        // Legal entity information
        public string? LegalEntityFullName { get; set; }
        public string? LegalEntityTin { get; set; }
        public string? LegalEntityAddress { get; set; }
    }
}
