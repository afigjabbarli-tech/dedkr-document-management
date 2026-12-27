namespace DEDKR.DocumentManagement.WebAPI.DTOs.Document
{
    public class LegalEntityCreateDTO
    {
        // Hüquqi şəxsin adı.
        public string? name { get; set; }

        // Hüquqi şəxsin vergi ödəyicisinin eyniləşdirmə nömrəsi (VÖEN).
        public string? tin { get; set; }

        // Hüquqi şəxsin ünvanı.
        public string? address { get; set; }
    }
}