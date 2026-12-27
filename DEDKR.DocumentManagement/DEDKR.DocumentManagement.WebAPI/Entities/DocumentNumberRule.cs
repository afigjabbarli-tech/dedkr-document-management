namespace DEDKR.DocumentManagement.WebAPI.Entities
{
    public class DocumentNumberRule
    {
        // Sənəd nömrəsi qaydasının unikal identifikatoru.
        public long DocumentNumberRuleId { get; set; }

        // Sənəd növünün unikal identifikatoru.
        public long DocumentTypeId { get; set; }

        // Sənəd nömrəsi sahəsinin adı.
        public string? NumberLabel { get; set; }

        // Sənəd nömrəsinin daxil edilməsinin məcburi olub-olmaması.
        public bool IsRequired { get; set; }

        // Sənəd nömrəsinin dəqiq simvol sayı.
        public int? ExactLength { get; set; }
    }
}
