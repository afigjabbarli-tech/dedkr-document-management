namespace DEDKR.DocumentManagement.WebAPI.DTOs.Document
{
    public class IndividualCreateDTO
    {
        public string? first_name { get; set; }
        public string? last_name { get; set; }
        public string? patronymic { get; set; }
        public string? fin { get; set; }
        public string? identity_document_serial_number { get; set; }
        public string? address { get; set; }
    }
}
