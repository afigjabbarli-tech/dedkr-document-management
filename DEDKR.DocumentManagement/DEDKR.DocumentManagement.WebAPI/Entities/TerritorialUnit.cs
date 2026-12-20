namespace DEDKR.DocumentManagement.WebAPI.Entities
{
    public class TerritorialUnit
    {
        public long Id { get; set; }

        public long? ParentTerritorialUnitId { get; set; }

        public long TerritorialUnitTypeId { get; set; }

        public string? OfficialCode { get; set; }

        public string? Name { get; set; }

        public string? SourceName { get; set; }
    }
}
