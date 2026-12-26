namespace DEDKR.DocumentManagement.WebAPI.DTOs.DocumentTypeField
{
    public class DocumentTypeFieldOptionDTO
    {
        public long document_type_field_id { get; set; }
        public string code { get; set; } = null!;
        public string name { get; set; } = null!;
        public string data_type { get; set; } = null!;
        public string input_type { get; set; } = null!;
        public bool is_required { get; set; }
        public int display_order { get; set; }
    }
}
