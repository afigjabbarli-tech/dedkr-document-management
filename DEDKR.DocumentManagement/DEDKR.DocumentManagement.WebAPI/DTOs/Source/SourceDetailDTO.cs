namespace DEDKR.DocumentManagement.WebAPI.DTOs.Source
{
    public class SourceDetailDTO
    {
        // General information
        public string name { get; set; } = null!;
        public string? short_name { get; set; }
        public string? abbreviation { get; set; }
        public string? description { get; set; }

        // Activity period
        public DateTime? activity_start_date { get; set; }
        public DateTime? activity_end_date { get; set; }
        public string? activity_period_note { get; set; }

        // Audit information
        public Guid? created_by { get; set; }
        public DateTime created_at { get; set; }
        public Guid? updated_by { get; set; }
        public DateTime? updated_at { get; set; }
    }
}
