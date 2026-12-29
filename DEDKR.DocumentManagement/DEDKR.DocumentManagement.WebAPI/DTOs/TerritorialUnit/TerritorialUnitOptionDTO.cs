using System.Text.Json.Serialization;

namespace DEDKR.DocumentManagement.WebAPI.DTOs.TerritorialUnit
{
    public sealed class TerritorialUnitOptionDTO
    {
        public long territorial_unit_id { get; set; }

        public string? full_address { get; set; }
    }
}
