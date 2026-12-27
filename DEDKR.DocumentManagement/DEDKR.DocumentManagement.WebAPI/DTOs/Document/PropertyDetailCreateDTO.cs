namespace DEDKR.DocumentManagement.WebAPI.DTOs.Document
{
    public class PropertyDetailCreateDTO
    {
        // İnzibati ərazi vahidinin identifikatoru.
        public long territorial_unit_id { get; set; }

        // Küçənin və ya prospektin identifikatoru.
        public long street_or_avenue_id { get; set; }

        // Əmlak növünün identifikatoru.
        public long property_type_id { get; set; }

        // Əmlakın nömrəsi.
        public string? property_number { get; set; }

        // Əmlakın texniki göstəriciləri.
        public PropertyTechnicalDetailCreateDTO technical_details { get; set; }
    }
}