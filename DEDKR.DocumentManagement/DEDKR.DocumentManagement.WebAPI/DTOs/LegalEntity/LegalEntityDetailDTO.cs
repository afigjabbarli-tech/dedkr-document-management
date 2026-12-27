namespace DEDKR.DocumentManagement.WebAPI.DTOs.LegalEntity
{
    public class LegalEntityDetailDTO
    {
        // Şəxsin unikal identifikatoru.
        public long person_id { get; set; }

        // Hüquqi şəxsin tam adı.
        public string? name { get; set; }

        // Hüquqi şəxsin vergi ödəyicisinin eyniləşdirmə nömrəsi (VÖEN).
        public string? tin { get; set; }

        // Hüquqi şəxsin ünvanı.
        public string? address { get; set; }
    }
}
