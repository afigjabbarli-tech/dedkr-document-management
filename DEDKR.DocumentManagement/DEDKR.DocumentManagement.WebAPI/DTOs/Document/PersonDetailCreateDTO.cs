namespace DEDKR.DocumentManagement.WebAPI.DTOs.Document
{
    public class PersonDetailCreateDTO
    {
        // Şəxsin növünün identifikatoru (fiziki və ya hüquqi şəxs).
        public long person_type_id { get; set; }

        // Fiziki şəxs barədə məlumatlar.
        public IndividualCreateDTO? individual { get; set; }

        // Hüquqi şəxs barədə məlumatlar.
        public LegalEntityCreateDTO? legal_entity { get; set; }
    }
}