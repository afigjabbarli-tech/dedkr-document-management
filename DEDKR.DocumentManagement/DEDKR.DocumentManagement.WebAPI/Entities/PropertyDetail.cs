namespace DEDKR.DocumentManagement.WebAPI.Entities
{
    public class PropertyDetail
    {
        public long Id { get; set; }
        public long DocumentId { get; set; }
        public long PropertyTypeId { get; set; }
        public long TerritorialUnitId { get; set; }
        public string? StreetOrAvenue { get; set; }
        public string? PropertyNumber { get; set; }
    }
}
