namespace DEDKR.DocumentManagement.WebAPI.DTOs.IssuingAuthorityCategory
{
    public class IssuingAuthorityCategoryWithCountDTO
    {
        public long issuing_authority_category_id { get; set; }

        public string name { get; set; } = null!;

        public string? description { get; set; }

        public long authority_count { get; set; }
    }
}
