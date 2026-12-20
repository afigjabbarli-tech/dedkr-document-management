namespace DEDKR.DocumentManagement.WebAPI.DTOs.Document
{
    public class PropertyDetailCreateDTO
    {
        public long property_type_id { get; set; }
        public long territorial_unit_id { get; set; }
        public string? street_or_avenue { get; set; }
        public string? property_number { get; set; }

        public PropertyTechnicalDetailCreateDTO? technical_details
        {
            get;
            set;
        }
    }
}
