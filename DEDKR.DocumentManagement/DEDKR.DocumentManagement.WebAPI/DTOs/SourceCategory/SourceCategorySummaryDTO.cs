namespace DEDKR.DocumentManagement.WebAPI.DTOs.SourceCategory
{
    public class SourceCategorySummaryDTO
    {
        public Guid uid { get; set; }
        public string name { get; set; } = null!;
        public string? description { get; set; }
        public int display_order { get; set; }
    }
}
