namespace DEDKR.DocumentManagement.WebAPI.DTOs.DocumentType
{
    public class DocumentNumberRuleDTO
    {
        // Sənəd nömrəsi sahəsinin adı.
        public string? number_label { get; set; }

        // Sənəd nömrəsinin daxil edilməsinin məcburi olub-olmaması.
        public bool is_required { get; set; }

        // Sənəd nömrəsinin dəqiq simvol sayı.
        public int? exact_length { get; set; }
    }
}
