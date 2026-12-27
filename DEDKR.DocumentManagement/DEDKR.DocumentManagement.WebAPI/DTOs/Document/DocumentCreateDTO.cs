namespace DEDKR.DocumentManagement.WebAPI.DTOs.Document
{
    public class DocumentCreateDTO
    {

        // Sənədin skan edilmiş nüsxələri.
        public List<IFormFile> document_scanned_copies { get; set; } = [];

        // Sənəd növünün unikal identifikatoru.
        public long document_type_id { get; set; }

        // Sənədi verən müəssisənin unikal identifikatoru.
        public long issuing_authority_id { get; set; }

        // Sənədin verilmə tarixi.
        public DateTime? document_date { get; set; }

        // Sənədin nömrəsi.
        public string? document_number { get; set; }

        // Şəxs barədə məlumatlar
        public List<PersonDetailCreateDTO> person_details { get; set; } = [];

        // Əmlak haqqında məlumat
        public PropertyDetailCreateDTO property_detail { get; set; }

    }
}
