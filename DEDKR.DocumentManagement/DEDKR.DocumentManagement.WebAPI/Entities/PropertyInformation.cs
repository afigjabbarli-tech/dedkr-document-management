namespace DEDKR.DocumentManagement.WebAPI.Entities
{
    public class PropertyInformation
    {
        public long Id { get; set; }

        public string PropertyNumber { get; set; } = null!;

        public long DocumentId { get; set; }

        public long PropertyTypeId { get; set; }

        public long? TerritorialUnitId { get; set; }

        public long? StreetId { get; set; }
    }
}