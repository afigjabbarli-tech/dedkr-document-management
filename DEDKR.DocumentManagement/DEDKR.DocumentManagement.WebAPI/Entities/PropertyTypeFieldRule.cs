namespace DEDKR.DocumentManagement.WebAPI.Entities
{
    public class PropertyTypeFieldRule
    {
        // Texniki xananın DTO daxilindəki property adı.
        public string FieldKey { get; set; } = null!;

        // Texniki xananın istifadəçiyə göstəriləcək başlığı.
        public string Label { get; set; } = null!;

        // Xananın görünmə vəziyyəti.
        public bool IsVisible { get; set; }

        // Xananın doldurulmasının məcburiliyi.
        public bool IsRequired { get; set; }

        // Xananın göstərilmə ardıcıllığı.
        public int? SortOrder { get; set; }
    }
}
