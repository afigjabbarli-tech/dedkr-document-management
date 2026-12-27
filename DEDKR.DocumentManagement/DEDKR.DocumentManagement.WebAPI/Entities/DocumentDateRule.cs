namespace DEDKR.DocumentManagement.WebAPI.Entities
{
    public class DocumentDateRule
    {
        public long DocumentDateRuleId { get; set; }

        public long DocumentTypeId { get; set; }

        public bool IsRequired { get; set; }
    }
}
