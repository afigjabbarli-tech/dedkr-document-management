 namespace DEDKR.DocumentManagement.WebAPI.DTOs.SourceCategory
{
    public class SourceCategoryDetailDTO
    {
        // General information
        public string name { get; set; } = null!;
        public string? description { get; set; }
        public int display_order { get; set; }

        // Audit information
        public Guid? created_by { get; set; }
        public DateTime created_at { get; set; }
        public Guid? updated_by { get; set; }
        public DateTime? updated_at { get; set; }
    }
}
