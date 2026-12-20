namespace DEDKR.DocumentManagement.WebAPI.DTOs.Document
{
    public class DocumentCreateDTO
    {
        // Sənədin rekvizitləri
        public long document_type_id { get; set; }
        public string document_name { get; set; } = null!;
        public string? issuing_authority_name { get; set; }
        public DateTime document_date { get; set; }
        public string document_number { get; set; } = null!;
        public string? signatory_name { get; set; }

        // Şəxs barədə məlumatlar
        public List<DocumentPersonCreateDTO> persons { get; set; } = [];

        // Əmlak haqqında məlumat
        public PropertyDetailCreateDTO? property_detail { get; set; }

        // Xüsusi məlumatlar
        public List<DocumentSpecialFieldCreateDTO> special_fields
        {
            get;
            set;
        } = [];

        public IFormFile scanned_document { get; set; } = null!;
    }
}
