namespace DEDKR.DocumentManagement.WebAPI.Entities
{
    public class DocumentTypeField
    {
        public long Id { get; set; }
        public long FieldDataTypeId { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string DataType { get; set; } = null!;
        public string UiControl { get; set; } = null!;
        public bool IsRequired { get; set; }
        public int DisplayOrder { get; set; }
    }
}
