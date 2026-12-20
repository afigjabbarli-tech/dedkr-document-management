namespace DEDKR.DocumentManagement.WebAPI.Entities
{
    public class DocumentPerson
    {
        public long Id { get; set; }
        public long DocumentId { get; set; }
        public long PersonTypeId { get; set; }
        public long? IndividualId { get; set; }
        public long? LegalEntityId { get; set; }
    }
}
