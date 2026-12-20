namespace DEDKR.DocumentManagement.WebAPI.DTOs.Document
{
    public class DocumentPersonCreateDTO
    {
        public long person_type_id { get; set; }
        public IndividualCreateDTO? individual { get; set; }
        public LegalEntityCreateDTO? legal_entity { get; set; }
    }
}
