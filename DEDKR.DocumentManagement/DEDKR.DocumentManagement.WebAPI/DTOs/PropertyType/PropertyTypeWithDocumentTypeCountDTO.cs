namespace DEDKR.DocumentManagement.WebAPI.DTOs.PropertyType
{
    public class PropertyTypeWithDocumentTypeCountDTO
    {
        public long value { get; set; }

        public string name { get; set; } = null!;

        public long document_type_count { get; set; }
    }
}
