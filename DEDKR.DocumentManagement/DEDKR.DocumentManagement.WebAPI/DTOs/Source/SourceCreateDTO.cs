namespace DEDKR.DocumentManagement.WebAPI.DTOs.Source
{
    public class SourceCreateDTO
    {
        public Guid source_category_uid { get; set; }

        // General information
        public string name { get; set; } = null!;
        public string? short_name { get; set; }
        public string? abbreviation { get; set; }
        public string? description { get; set; }

        // Activity period
        public DateTime? activity_start_date { get; set; }
        public DateTime? activity_end_date { get; set; }
        public string? activity_period_note { get; set; }
    }
}
