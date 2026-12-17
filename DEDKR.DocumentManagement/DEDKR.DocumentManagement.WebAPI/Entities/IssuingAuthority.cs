namespace DEDKR.DocumentManagement.WebAPI.Entities
{
    public class IssuingAuthority
    {
        public long Id { get; set; }
        public long CategoryId { get; set; }
        public string? Name { get; set; }
        public DateTime? ActivityStartDate { get; set; }
        public DateTime? ActivityEndDate { get; set; }
        public string? ActivityPeriodNote { get; set; }
    }
}
