using DEDKR.DocumentManagement.WebAPI.DTOs.PropertyType;

namespace DEDKR.DocumentManagement.WebAPI.DTOs.DocumentType
{
    public class MainDocumentTypeOptionDTO
    {

        public long value { get; set; }

        public string? label { get; set; }

        public int? child_document_type_count { get; set; }

        public List<PropertyTypeOptionDTO> property_types
        {
            get;
            set;
        } = [];

    }
}
