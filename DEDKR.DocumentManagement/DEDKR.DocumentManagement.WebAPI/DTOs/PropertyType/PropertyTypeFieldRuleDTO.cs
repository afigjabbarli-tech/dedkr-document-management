namespace DEDKR.DocumentManagement.WebAPI.DTOs.PropertyType
{
    public class PropertyTypeFieldRuleDTO
    {
        // Texniki xananın açarı.
        public string field_key { get; set; } = null!;

        // Texniki xananın başlığı.
        public string label { get; set; } = null!;

        // Xananın görünmə vəziyyəti.
        public bool is_visible { get; set; }

        // Xananın məcburilik vəziyyəti.
        public bool is_required { get; set; }

        // Xananın göstərilmə ardıcıllığı.
        public int? sort_order { get; set; }
    }
}
